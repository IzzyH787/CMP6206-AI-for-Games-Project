using System.IO;
using Unity.VisualScripting;
using UnityEngine;

public class Dog : MonoBehaviour
{
    [Header("General")]
    // Default facing +x axis 
    [SerializeField] private DogState state;
    Pathfinding pathfindingComponent;
    float lastStateChangeTime;

    [Header("Movement")]
     private float rotationSpeed = 20.0f;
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
    bool isCircling;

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

        //Debug.Log($"Current dog state: {state}");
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
        lastNodePlayerSeen = WorldGrid.Instance.NodeFromGameObject(Player.Instance.gameObject);
    }
    private bool CanSeePlayer()
    {
        return gameObject.GetComponent<AISensor>().IsInSight(Player.Instance.gameObject, false);
    }

    public void UpdateState(DogState _state)
    {
        //Debug.Log($"State changes from {state} to {_state}");
        state = _state;
        lastStateChangeTime = Time.time;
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
            //Debug.Log("Can see player");
            pathfindingComponent.FindPathFromSelfToObject(Player.Instance.gameObject);
        }
        else
        {
            //Debug.Log("Cant see player");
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
                if (WorldGrid.Instance.NodeFromGameObject(gameObject) == lastNodePlayerSeen && !isConfused)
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

        pathfindingComponent.Pathfind(speed, rotationSpeed);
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
            //Debug.Log($"Following {_targetPos}");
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
        if (commandFirstFrame || wanderDestination == null || Utilities.CalculateDistanceToPosition(gameObject, wanderDestination) < distanceToDestinationThreshold)
        {
            commandFirstFrame = false;
            wanderDestination = Utilities.RandomWalkablePosition();
            pathfindingComponent.FindPathFromSelfToPosition(wanderDestination);
        }

        // A* to position
        pathfindingComponent.Pathfind(speed, rotationSpeed);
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
        if (commandFirstFrame || pathfindingComponent.currentPathToFollow.Count == 0)
        {
            commandFirstFrame= false;
            pathfindingComponent.CreateWalkUpPath();
        }

        // If path not created (no nodes in front), return to wander state
        if (pathfindingComponent.currentPathToFollow.Count == 0 || pathfindingComponent.currentPathToFollow == null)
            UpdateState(DogState.WANDERING);
        else
            pathfindingComponent.Pathfind(speed, rotationSpeed);
    }
    /// <summary>
    /// Used by come by and away commands
    /// </summary>
    /// <param name="_clockwise"></param>
    public void HandleCirclingBehvaiour(bool _clockwise)
    {
        // Reset vars if first frame of command
        if (commandFirstFrame)
        {
            commandFirstFrame = false;

            isCircling = false;
        }

        if(!isCircling) 
        {
            Vector3 flockCentre = SheepFlockManager.Instance.CentreOfFlock();
            float distToCentre = Vector3.Distance(transform.position, flockCentre);
            // If close enough start circling
            if (distToCentre < circlingRadius && distToCentre > (circlingRadius - circlingRadiusMargin))
            {
                isCircling = true;
                pathfindingComponent.CreateRoundPath(flockCentre, transform.position, _clockwise);
            }
            // Not close enough yet keep navgiating towards centre
            else
            {
                // Find nearest point in circling radius
                Vector3 centreToDog = transform.position - flockCentre;
                Vector3 target = flockCentre + centreToDog * (circlingRadius - (circlingRadiusMargin / 2));
                pathfindingComponent.FindPathFromSelfToPosition(target);
            }
        }

        // If path not complete
        if (pathfindingComponent.currentPathToFollow.Count > 0)
            pathfindingComponent.Pathfind(speed, rotationSpeed); // Path will have been decided by prior checks 
        // Path complete return to wander state
        else
        {
            isCircling = false;
            UpdateState(DogState.WANDERING);
        }
    }
    public void ComeBy()
    {
        HandleCirclingBehvaiour(true);
    }
    public void Away()
    {
        HandleCirclingBehvaiour(false);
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

        commandFirstFrame = true;
        UpdateCommandTime();
        UpdateState(DogState.COME_BY);
    }
    public void OnAway()
    {
        if (!IfCommandDelayPassed())
            return;

        commandFirstFrame = true;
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
        lastHereCallNode = WorldGrid.Instance.NodeFromGameObject(Player.Instance.gameObject);

        UpdateCommandTime();
        UpdateState(DogState.FOLLOWING);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        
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
