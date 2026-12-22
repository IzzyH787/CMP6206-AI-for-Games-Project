using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Random = UnityEngine.Random;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Move to Random Point", story: "[Self] moves to random point in bounds", category: "Action", id: "82b96ac327e00abebf47449cd9553708")]
public partial class MoveToRandomPointAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<Transform> minBounds;
    [SerializeReference] public BlackboardVariable<Transform> maxBounds;
    [SerializeReference] public BlackboardVariable<float> distThreshold;

    Vector3 targetPos;
    Pathfinding pathfindingComponent;
    protected override Status OnStart()
    {
        if (minBounds.Value == null || maxBounds.Value == null)
            return Status.Failure;

        pathfindingComponent = Self.Value.GetComponent<Pathfinding>();

        if (pathfindingComponent == null)
            return Status.Failure;

        targetPos = new Vector3(
            Random.Range(minBounds.Value.position.x, maxBounds.Value.position.x), 
            0, 
            Random.Range(minBounds.Value.position.z, maxBounds.Value.position.z));

        pathfindingComponent.FindPathFromSelfToPosition(targetPos);

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

