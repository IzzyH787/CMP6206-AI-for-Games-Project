using System.IO;
using Unity.VisualScripting;
using UnityEngine;

public class Dog : MonoBehaviour
{
    [Header("General")]
    // Default facing +x axis 
    private DogState state;
    Pathfinding pathfindingComponent;
    float lastStateChangeTime;

    [Header("Movement")]
     private float rotationSpeed = 2.0f;
     private float speed = 9.0f;
     private float minSpeed = 3.0f;
     private float maxSpeed = 9.0f;
    [SerializeField] private float distanceToDestinationThreshold = .5f;

    [Header("Following Behaviour")]
    [SerializeField] private float distanceBehindPlayer = 2.0f;

    [Header("Commands")]
    private float lastCommandTime = 0.0f;
    [SerializeField] private float commandDuration = 30.0f;
    [SerializeField] private float idleTimeUntilSleep = 1000.0f;
    /// <summary> Prevent player spamming commands </summary>
    private float commandDelay = 1f;

    [Header("Wandering Behaviour")]
    Vector3 wanderDestination;

    [Header("Circling Behvaiours")]
    float circlingRadius= 30f;
    float circlingRadiusMargin = 10f;
    Vector3 lastCentreOfFlock;
    Vector3 circlingCentre;
    Vector3 nextTargetWayPoint;
    bool isCircling;
    bool hasWayPoint = false;
    float angleStep = 15;
    bool commandFirstFrame = false; 
    // Used for pathfinding when following player

    /// <summary> Stores when player was last in line of sight </summary>
    private float lastTimePlayerSeen;

    /// <summary> Stores node player was in when last in line of sight </summary>
    private Node lastNodePlayerSeen;

    /// <summary> Stores time player last performed here command </summary>
    private float lastHereCommandTime;

    /// <summary> Stores node player was in when last in line of sight </summary>
    private Node lastHereCallNode;

    bool isConfused;
    [SerializeField] float timeConfusedUntilWander = 3.0f;
    float timeGotConfused;

    private void Awake()
    {
        pathfindingComponent = GetComponent<Pathfinding>();
        UpdateState(DogState.WANDERING);
    }
    void Update()
    {
        CheckForCommands();
        UpdateIfCanSeePlayer();

        Debug.Log($"Current dog state: {state}");
        switch (state)
        {
            case DogState.WANDERING:
                //CheckIfShouldSleep();
                Wander();
                break;
            case DogState.FOLLOWING:
                CheckIfShouldIdle();
                FollowPlayer();
                break;
            case DogState.SLEEPING:
                Sleep();
                break;
            case DogState.SIT:
                CheckIfShouldSleep();
                Sit();
                break;
            case DogState.WALK_UP:
                WalkUp();
                break;
            case DogState.COME_BY:
                ComeBy();
                break;
            case DogState.AWAY:
                Away();
                break;
            default:
                break;
        }

    }

    private void UpdateIfCanSeePlayer()
    {
        if (!CanSeePlayer())
            return;

        lastTimePlayerSeen = Time.time;
        lastNodePlayerSeen = Grid.Instance.NodeFromGameObject(Player.Instance.gameObject);
    }
    private bool CanSeePlayer()
    {
        return gameObject.GetComponent<AISensor>().IsInSight(Player.Instance.gameObject, false);
    }

    public void UpdateState(DogState _state)
    {
        Debug.Log($"State changes from {state} to {_state}");
        state = _state;
        lastStateChangeTime = Time.time;

        if (_state == DogState.COME_BY || _state == DogState.AWAY)
            commandFirstFrame = true;
    }
    public void FollowPlayer()
    {
        // Check if dog is already close enough to player
        if (Utilities.CalculateDistanceToObject(gameObject, Player.Instance.gameObject) < distanceBehindPlayer)
            return;

        // Check if player is currently in line of sight
        if (gameObject.GetComponent<AISensor>().IsInSight(Player.Instance.gameObject, false))
        {
            Debug.Log("Can see player");
            pathfindingComponent.FindPathFromSelfToObject(Player.Instance.gameObject);
        }
        else
        {
            Debug.Log("Cant see player");
            // Check if dog has seen player since command was given
            if (lastHereCommandTime > lastTimePlayerSeen)
            {
                // If most recent was command, follow sound (location of player when command given)
                pathfindingComponent.FindPathFromSelfToPosition(lastHereCallNode.worldPosition);
            }
            // If most recent was seeing player, follow last seen player location
            else
            {
                // If already at last time seeing player, enter conufsed state
                if (Grid.Instance.NodeFromGameObject(gameObject) == lastNodePlayerSeen && !isConfused)
                {
                    isConfused = true;
                    timeGotConfused = Time.time;
                }

                // If has been consufed for long enough return to wander state
                if(Time.time - timeGotConfused >= timeConfusedUntilWander)
                    UpdateState(DogState.WANDERING);

                pathfindingComponent.FindPathFromSelfToPosition(lastNodePlayerSeen.worldPosition);
            }
        }

        Pathfind();
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="_targetPos"></param>
    /// <param name="_needToCheckDist">If true, dog will stop following position if close enough. Should be false for nodes</param>
    public void Follow(Vector3 _targetPos, bool _ignoreDistCheck = false)
    {
        // Only move if far away from target || or dist check can be ignored
        if (Vector3.Distance(gameObject.transform.position, _targetPos) >= distanceToDestinationThreshold || _ignoreDistCheck)
        {
            Debug.Log($"Following {_targetPos}");
            // Rotate towards position
            gameObject.transform.rotation = Quaternion.Lerp(gameObject.transform.rotation,
                Quaternion.LookRotation(_targetPos - transform.position),
                rotationSpeed * Time.deltaTime);

            // Move towards player
            gameObject.transform.position += transform.forward * speed * Time.deltaTime;
        }
    }
    public void Wander()
    {
        // Check if new point need to be picked
        if (wanderDestination == null || Utilities.CalculateDistanceToPosition(gameObject, wanderDestination) < distanceToDestinationThreshold)
        {
            wanderDestination = Utilities.RandomWalkablePosition();
        }

        // A* to position
        pathfindingComponent.FindPathFromSelfToPosition(wanderDestination);
        Pathfind();
    }

    /// <summary>
    /// Performs A* pathfinding with last found path
    /// </summary>
    public void Pathfind()
    {
        // Check path has been found
        if (pathfindingComponent.currentPathToFollow.Count <= 0)
            return; // No path found so skip tracking this frame

        Debug.Log("Path found, navigating to next node");
        // Check if dog is currently on next node in path if so remove node
        if (Grid.Instance.NodeFromGameObject(gameObject) == pathfindingComponent.currentPathToFollow[0])
        {
            pathfindingComponent.currentPathToFollow.RemoveAt(0);
        }

        // VCheck there are still nodes in path - prevent null reference
        if (pathfindingComponent.currentPathToFollow.Count > 0) 
        {
            // Navigate towards next node
            Follow(pathfindingComponent.currentPathToFollow[0].worldPosition, true);
        }
        else
        {
            Debug.Log("No nodes left in path, dog must be at target");
        }
    }
    public void Sleep()
    {
        // TO DO: Implement sleep behaviour
    }
    public void Sit()
    {
        // TO DO: Implement sit behaviour
    }
    public void WalkUp()
    {
        // Get next walkable node in front of dog

        // Path find to it
        // Move towards facing direction
        gameObject.transform.position += transform.forward * speed * Time.deltaTime;

    }
    public void ComeBy()
    {
        // Reset properties on each commmand
        if (commandFirstFrame)
        {
            commandFirstFrame = false;

            isCircling = false;
            hasWayPoint = false;
        }
        // Find centre of all sheep
        lastCentreOfFlock = SheepFlockManager.Instance.CentreOfFlock();

        float distToCentre = Utilities.CalculateDistanceToPosition(gameObject, lastCentreOfFlock);
        Debug.Log($"Dog dist from centre of flock {distToCentre}");
        float targetRadius = circlingRadius - (circlingRadiusMargin / 2);

        Vector3 dirFromCentre = (gameObject.transform.position - lastCentreOfFlock);
        // Prevent zero direction if dog already at centre
        if (dirFromCentre.sqrMagnitude < 0.001f)
            dirFromCentre = Vector3.right;

        dirFromCentre.y = 0;
        dirFromCentre.Normalize();

        if (isCircling)
        {
            // If has way point and close enough OR not have waypoint - find new waypoint
            if (Vector3.Distance(transform.position, nextTargetWayPoint) <= distanceToDestinationThreshold || !hasWayPoint)
            {
                Debug.Log($"New way point needed, dist: {Vector3.Distance(transform.position, nextTargetWayPoint)}");
                GetNextWayPoint(targetRadius, angleStep);
            }    
            Debug.Log("Navigating to way point");
            Follow(nextTargetWayPoint);    
        }
        // Not circling
        else
        {
            Vector3 nearestPosInCirclingArea = lastCentreOfFlock + (dirFromCentre * targetRadius);
            nearestPosInCirclingArea.y = transform.position.y; // Prevent y difference

            // If now near point in radius to start circling
            if(Vector3.Distance(transform.position, nearestPosInCirclingArea) <= distanceToDestinationThreshold)
            {
                Debug.Log("Starting circling");
                isCircling = true;
                circlingCentre = lastCentreOfFlock;
                hasWayPoint = false;
                GetNextWayPoint(targetRadius, 15);
            }
            // Pathfind to nearest point in radius to start curcling
            else
            {
                Debug.Log("Navigating to circling radius");
                pathfindingComponent.FindPathFromSelfToPosition(nearestPosInCirclingArea);
                Pathfind();
            }
        }
    }

    public void GetNextWayPoint(float _radius, float _angleStep)
    {
        if (hasWayPoint)
            nextTargetWayPoint = pathfindingComponent.NextPointOnCurvePath(circlingCentre, gameObject.transform.position, _radius, _angleStep);
        // Use current waypoint to find next one
        else
            nextTargetWayPoint = pathfindingComponent.NextPointOnCurvePath(circlingCentre, nextTargetWayPoint, _radius, _angleStep);

        hasWayPoint = true;
    }
    public void Away()
    {
        // TO DO: Implement away behaviour
    }
    public bool IfCommandDelayPassed()
    {
        return Time.time - lastCommandTime >= commandDelay;
    }
    public void UpdateCommandTime()
    {
        lastCommandTime = Time.time;
    }

    public void CheckIfShouldIdle() 
    { 
        if (Time.time - lastCommandTime > commandDuration)
        {
            UpdateState(DogState.WANDERING);
        }
    }
    public void CheckIfShouldSleep()
    {
        if (Time.time - lastCommandTime > idleTimeUntilSleep)
        {
            UpdateState(DogState.SLEEPING);
        }
    }
    public void CheckForCommands()
    {
        //Debug.Log($"Sit: {PlayerCommands.SitCommandGiven}, Walk: {PlayerCommands.WalkUpCommandGiven}, Come By: {PlayerCommands.ComeByCommandGiven}, Away: {PlayerCommands.AwayCommandGiven}");
        if (PlayerCommands.SitCommandGiven)
            OnSit();
        else if (PlayerCommands.WalkUpCommandGiven)
            OnWalkUp();
        else if (PlayerCommands.ComeByCommandGiven)
            OnComeBy();
        else if (PlayerCommands.AwayCommandGiven)
            OnAway();
        else if (PlayerCommands.HereCommandGiven)
            OnHere();
    }

    public void OnComeBy()
    {
        if (!IfCommandDelayPassed())
            return;

        UpdateCommandTime();
        UpdateState(DogState.COME_BY);
    }
    public void OnAway()
    {
        if (!IfCommandDelayPassed())
            return;

        UpdateCommandTime();
        UpdateState(DogState.AWAY);
    }
    public void OnWalkUp()
    {
        if (!IfCommandDelayPassed())
            return;

        UpdateCommandTime();
        UpdateState(DogState.WALK_UP);
    }
    public void OnSit()
    {
        if (!IfCommandDelayPassed())
            return;

        UpdateCommandTime();
        UpdateState(DogState.SIT);
    }
    public void OnHere()
    {
        if (!IfCommandDelayPassed())
            return;

        lastHereCommandTime = Time.time;
        lastHereCallNode = Grid.Instance.NodeFromGameObject(Player.Instance.gameObject);

        UpdateCommandTime();
        UpdateState(DogState.FOLLOWING);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawSphere(wanderDestination, 0.7f);

        if (state == DogState.COME_BY || state == DogState.AWAY) 
        {
            // Draw found centre of sheep
            Gizmos.color = Color.white;
            Gizmos.DrawSphere(lastCentreOfFlock, 0.7f);
            Gizmos.DrawSphere(nextTargetWayPoint, 0.7f);
            Gizmos.DrawLine(gameObject.transform.position, nextTargetWayPoint);

            // Draw min radius for circling
            Gizmos.DrawWireSphere(lastCentreOfFlock, circlingRadius - circlingRadiusMargin);
            // Draw max radius for circling
            Gizmos.DrawWireSphere(lastCentreOfFlock, circlingRadius);

            if (isCircling)
            {
                // Draw circling properties
                Gizmos.color = Color.purple;
                Gizmos.DrawSphere(circlingCentre, 0.7f);
                Gizmos.DrawLine(circlingCentre, transform.position);
                Gizmos.DrawLine(circlingCentre, nextTargetWayPoint);
            }
            
        }


        if (Grid.Instance == null || pathfindingComponent.currentPathToFollow == null || pathfindingComponent.currentPathToFollow.Count <= 0)
            return;

        foreach (Node node in pathfindingComponent.currentPathToFollow)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawCube(node.worldPosition, Vector3.one * (Grid.Instance.nodeDiameter - 0.1f)); // Draws cubes for each node in grid (-.1 to give small gap in gizmos drawn
        }
    }
}

public enum DogState
{
    WANDERING,
    FOLLOWING,
    SLEEPING,
    SIT,
    WALK_UP,
    COME_BY,
    AWAY,
    NUM_OF_STATES
}
