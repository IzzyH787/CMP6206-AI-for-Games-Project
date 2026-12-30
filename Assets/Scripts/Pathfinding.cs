using UnityEngine;
using System.Collections.Generic;

public class Pathfinding : MonoBehaviour
{
    //public Transform seeker, target;
    public List<Node> currentPathToFollow;
    public Color pathColor;
    bool lackOfPathWarningSent;

    public void FindPathFromSelfToObject(GameObject _obj)
    {
        FindPath(transform.position, _obj.transform.position);
    }
    public void FindPathFromSelfToPosition(Vector3 _pos)
    {
        FindPath(transform.position, _pos);
    }
    public void FindPath(Vector3 _startPosition, Vector3 _targetPosition)
    {
        WorldGrid.Instance.ResetNodes(); // Reset previous costs found for nodes

        Node startNode = WorldGrid.Instance.NodeFromWorldPoint(_startPosition);
        Node targetNode = WorldGrid.Instance.NodeFromWorldPoint(_targetPosition);

        Heap<Node> openSet = new Heap<Node>(WorldGrid.Instance.MaxSize);
        HashSet<Node> closedSet = new HashSet<Node>();

        openSet.AddItem(startNode);

        while (openSet.Count > 0)
        {
            Node currentNode = openSet.RemoveFirst();
            closedSet.Add(currentNode);

            if (currentNode == targetNode)
            {
                RetracePath(startNode, targetNode);
                return; // Exit out as found path to node
            }

            foreach (Node neighbour in WorldGrid.Instance.GetNeighbours(currentNode))
            {
                if (!neighbour.isWalkable || closedSet.Contains(neighbour))
                    continue; // Skip node if not waklable or already been checked

                int newMovementCostToNeighbour = currentNode.gCost + GetDistance(currentNode, neighbour);

                // Checks if this path has found a better route to neighbour than found previously or neighbour not been found yet
                if (newMovementCostToNeighbour < neighbour.gCost || !openSet.Contains(neighbour))
                {
                    neighbour.gCost = newMovementCostToNeighbour;
                    neighbour.hCost = GetDistance(neighbour, targetNode);
                    neighbour.parent = currentNode;

                    if (!openSet.Contains(neighbour)) // TO DO: Avoid repeated check
                        openSet.AddItem(neighbour);
                }
            }
        }
    }

    void RetracePath(Node _startNode, Node _endNode)
    {
        List<Node> path = new List<Node>();
        Node currentNode = _endNode; // start at end as retracing path

        while (currentNode != _startNode)
        {
            path.Add(currentNode);
            currentNode = currentNode.parent;
        }

        path.Reverse(); // Sorts list to be start -> end
        currentPathToFollow = path;
    }
    public int GetDistance(Node _nodeA, Node _nodeB)
    {
        int distanceX = Mathf.Abs(_nodeA.gridX - _nodeB.gridX);
        int distanceY = Mathf.Abs(_nodeA.gridY - _nodeB.gridY);

        if (distanceX > distanceY)
            // Will need to move diagnonally upwards then straight horizontally
            return (14*distanceY) + (10 * (distanceX - distanceY)); // 14 used to mimic sqrt2 being diagonal dist, 10 used to mimic 1 being horizontal/vertical dist

        // Will move digagonally sideways then straight vertically
        return (14 * distanceX) + (10 * (distanceY -  distanceX));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="_centrePos"></param>
    /// <param name="_radius"></param>
    /// <param name="_startPos"></param>
    /// <param name="_angleSteps">If circular path was created about centre how many way points would be used</param>
    public Vector3 NextPointOnCurvePath(Vector3 _centrePos, Vector3 _startPos, float _radius = 10, float _angleStep = 15, bool _clockwise = true)
    {
        /*Vector3 centreToStartDir = _startPos - _centrePos;
        centreToStartDir.y = 0; // No vertical position
        //float startAngle = Vector3.SignedAngle(Vector3.right, centreToStartDir, Vector3.up); // angle in degrees - guaranteed to be positive

        float nextAngle = _clockwise ? startAngle + _angleStep : startAngle - _angleStep;
        nextAngle *= Mathf.Deg2Rad; // position calc needs to be done in radians

        Vector3 nextWayPointPos = _centrePos + new Vector3(_radius * Mathf.Cos(nextAngle), 0, _radius * Mathf.Sin(nextAngle));
        return nextWayPointPos;*/

        Vector3 centreToObject = _startPos - _centrePos;
        Vector3 centreToWayPoint = _clockwise ? Quaternion.AngleAxis(_angleStep, Vector3.up) * centreToObject : Quaternion.AngleAxis(-_angleStep, Vector3.up) * centreToObject;
        Vector3 wayPoint = centreToWayPoint + _centrePos;
        return wayPoint;
    }

    public Node nextNodeInFront()
    {
        Node currentNode = WorldGrid.Instance.NodeFromGameObject(gameObject);
        Node nextNode = currentNode;
        int iterations = 1;
        while (nextNode == currentNode)
        {
            nextNode = WorldGrid.Instance.NodeFromWorldPoint(transform.position + (transform.forward.normalized * ((WorldGrid.Instance.nodeDiameter / 2) * iterations)));
            iterations++;
        }
        return nextNode;
    }

    /// <summary>
    /// Performs A* pathfinding with last found path
    /// </summary>
    public void Pathfind(float _speed, float _rotationSpeed)
    {
        // Check path has been found
        if (currentPathToFollow.Count <= 0)
            return; // No path found so skip tracking this frame

        //Debug.Log("Path found, navigating to next node");
        // Check if dog is currently on next node in path if so remove node
        if (WorldGrid.Instance.NodeFromGameObject(gameObject) == currentPathToFollow[0])
        {
            currentPathToFollow.RemoveAt(0);
        }

        // VCheck there are still nodes in path - prevent null reference
        if (currentPathToFollow.Count > 0)
        {
            // Navigate towards next node
            MoveToPosition(currentPathToFollow[0].worldPosition, _speed, _rotationSpeed);
        }
        else
        {
            //Debug.Log("No nodes left in path, must be at target");
        }
    }

    public void MoveToPosition(Vector3 _targetPos, float _speed, float _rotationSpeed)
    {
        //Debug.Log($"Moving to {_targetPos} ata speed {_speed}");
        // Rotate towards position
        gameObject.transform.rotation = Quaternion.Lerp(gameObject.transform.rotation,
            Quaternion.LookRotation(_targetPos - transform.position),
            _rotationSpeed * Time.deltaTime);

        // Move towards player
        gameObject.transform.position += transform.forward * _speed * Time.deltaTime;
        
    }

    private void OnDrawGizmos()
    {
        // Prevent spam out of play mode
        if (!Application.isPlaying) 
            return;

        if (currentPathToFollow == null || currentPathToFollow.Count == 0)
        {
            if (!lackOfPathWarningSent)
            {
                lackOfPathWarningSent = true; // Prevent console spam
                Debug.Log($"{gameObject.name} has no path");
            }
            return;
        }

        foreach (Node node in currentPathToFollow)
        {
            Gizmos.color = pathColor;
            Gizmos.DrawCube(node.worldPosition, Vector3.one * (WorldGrid.Instance.nodeDiameter - 0.1f)); // Draws cubes for each node in grid (-.1 to give small gap in gizmos drawn
        }
        lackOfPathWarningSent = false;
    }
}
