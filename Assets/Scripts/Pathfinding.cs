using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.LightTransport;

public class Pathfinding : MonoBehaviour
{
    //public Transform seeker, target;
    public List<Node> currentPathToFollow;
    public Color pathColor;
    bool lackOfPathWarningSent;

    public List<Node> FindPathFromSelfToObject(GameObject _obj, bool _overridePath = true)
    {
        return FindPath(transform.position, _obj.transform.position, _overridePath);
    }
    public List<Node> FindPathFromSelfToPosition(Vector3 _pos, bool _overridePath = true)
    {
        return FindPath(transform.position, _pos, _overridePath);
    }
    public List<Node> FindPathFromNodeToNode(Node _startNode, Node _endNode, bool _overridePath = false)
    {
        return FindPath(_startNode.worldPosition, _endNode.worldPosition, _overridePath);
    }
    public List<Node> FindPath(Vector3 _startPosition, Vector3 _targetPosition, bool _overridePath = true)
    {
        List<Node> path = new List<Node>();

        Debug.Log($"{gameObject.name} finding new path...");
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
                path = RetracePath(startNode, targetNode, _overridePath);
                return path; // Exit out as found path to node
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
        return path;
    }

    List<Node> RetracePath(Node _startNode, Node _endNode, bool _overridePath = true)
    {
        List<Node> path = new List<Node>();
        Node currentNode = _endNode; // start at end as retracing path

        while (currentNode != _startNode)
        {
            path.Add(currentNode);
            currentNode = currentNode.parent;
        }

        path.Reverse(); // Sorts list to be start -> end

        if (_overridePath)
            currentPathToFollow = path;

        return path;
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
    /// Creates a round path from object's start position about given centre
    /// </summary>
    /// <param name="_centrePos"></param>
    /// <param name="_startPos"></param>
    /// <param name="_degreesOfPath">How far the [ath should curve about the centre, by default 270 degrees</param>
    /// <param name="_clockwise"></param>
    public void CreateRoundPath(Vector3 _centrePos, Vector3 _startPos, bool _clockwise = true, int _degreesOfPath = 270)
    {
        Debug.Log($"{gameObject.name} finding new round path...");
        currentPathToFollow.Clear();
        Node startNode = WorldGrid.Instance.NodeFromWorldPoint(_startPos);
        Vector3 centreToObject = _startPos - _centrePos;
        for (int i = 0; i < _degreesOfPath ; i++)
        {
            Vector3 centreToWayPoint = _clockwise ? Quaternion.AngleAxis(i, Vector3.up) * centreToObject : Quaternion.AngleAxis(-i, Vector3.up) * centreToObject;
            Vector3 wayPoint = centreToWayPoint + _centrePos;
            Node wayPointNode = WorldGrid.Instance.NodeFromWorldPoint(wayPoint);
            // If next node NOT null, NOT  start node, NOT already in path AND IS walkable
            if (wayPointNode != null && wayPointNode != startNode && !currentPathToFollow.Contains(wayPointNode) && wayPointNode.isWalkable) 
            { 
                // If first node to add to path or adjacent to last node
                if (currentPathToFollow.Count == 0 || WorldGrid.Instance.GetNeighbours(currentPathToFollow.Last()).Contains(wayPointNode))
                    currentPathToFollow.Add(wayPointNode);
                // Gap between this node and last in path so pathfind gap
                else
                {
                    foreach(Node _node in FindPathFromNodeToNode(currentPathToFollow.Last(), wayPointNode, false))
                    {
                        // Prevent adding duplicate nodes
                        if (!currentPathToFollow.Contains(_node))
                            currentPathToFollow.Add(_node);
                    }
                }
            }
        }
    }
    /// <summary>
    /// Returnbs next node in front of object. Will return nul if no node found (on edge of grid)
    /// </summary>
    /// <returns></returns>
    public Node NextWalkableNodeInFront(Node _startNode, Vector3 _forwardDir)
    {;
        Node nextNode = null;
        // Small increment to avoid edge cases of missing nodes
        float step = WorldGrid.Instance.nodeDiameter / 10;
        int maxSteps = 10000; // To prevent infintie loop if missing null check
        for (int i = 0; i < maxSteps; i++)
        {
            Vector3 checkPos = _startNode.worldPosition + (_forwardDir * i * step);
            // If out of world bounds quit
            if (checkPos.x < WorldBounds.Instance.MinBound.position.x || checkPos.z < WorldBounds.Instance.MinBound.position.z ||
                checkPos.x > WorldBounds.Instance.MaxBound.position.x || checkPos.z > WorldBounds.Instance.MaxBound.position.z)
                return null;

            Node nodeToCheck = WorldGrid.Instance.NodeFromWorldPoint(checkPos);

            // Outside of grid - stop check
            if (nodeToCheck == null)
                return null;

            if (nodeToCheck != _startNode && nodeToCheck.isWalkable)
            {
                nextNode = nodeToCheck;
                return nextNode;
            }
        }
        return null;
    }
    /// <summary>
    /// Creates path for dog to follow when Walk Up Path command called
    /// </summary>
    /// <param name="nodesInPath">Number of nodes should be in planned path</param>
    /// <returns></returns>
    public List<Node> CreateWalkUpPath(bool _overridePath = true, int _nodesInPath = 10)
    {
        List<Node> path = new List<Node>();
        Node startNode = WorldGrid.Instance.NodeFromGameObject(gameObject);
        for (int i = 0; i < _nodesInPath; i++)
        {
            if (path.Count > 0)
                startNode = path.Last();

            Node nextNode = NextWalkableNodeInFront(startNode, transform.forward);

            // No more nodes in front - at edge of grid
            if (nextNode == null)
                return path;

            // Pathfind to next walkable node in front
            List<Node> pathToNextNode = FindPathFromNodeToNode(startNode, nextNode);

            // Path not found, quite early
            if (pathToNextNode == null || pathToNextNode.Count == 0)
                return path;

            foreach(Node _node in pathToNextNode)
                path.Add(_node);
        }

        if (_overridePath)
            currentPathToFollow = path;

        return path;
    }
    /// <summary>
    /// Performs A* pathfinding with last found path
    /// </summary>
    public void Pathfind(float _speed, float _rotationSpeed)
    {
        // Check path has been found
        if (currentPathToFollow.Count <= 0)
            return; // No path found so skip tracking this frame

        // Check if currently on close enough to next node in path if so remove node
        if (Vector3.Distance(gameObject.transform.position, currentPathToFollow[0].worldPosition) < WorldGrid.Instance.nodeDiameter * 0.5f)
        {
            currentPathToFollow.RemoveAt(0);
        }

        // VCheck there are still nodes in path - prevent null reference
        if (currentPathToFollow.Count > 0)
        {
            // Navigate towards next node
            MoveToPosition(currentPathToFollow[0].worldPosition, _speed, _rotationSpeed);
        }

    }

    public void MoveToPosition(Vector3 _targetPos, float _speed, float _rotationSpeed)
    {
        _targetPos.y = transform.position.y; // Prevent diff in y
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
