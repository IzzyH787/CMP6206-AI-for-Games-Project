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
    [SerializeReference] public BlackboardVariable<Pathfinding> pathfindingComponent;
    [SerializeReference] public BlackboardVariable<Transform> minBounds;
    [SerializeReference] public BlackboardVariable<Transform> maxBounds;
    [SerializeReference] public BlackboardVariable<float> distThreshold;
    [SerializeReference] public BlackboardVariable<float> speed;
    [SerializeReference] public BlackboardVariable<float> rotationSpeed
        ;

    Vector3 targetPos;
    protected override Status OnStart()
    {
        if (minBounds.Value == null || maxBounds.Value == null || pathfindingComponent == null)
            return Status.Failure;

        targetPos = new Vector3(
            Random.Range(minBounds.Value.position.x, maxBounds.Value.position.x), 
            0, 
            Random.Range(minBounds.Value.position.z, maxBounds.Value.position.z));

        pathfindingComponent.Value.FindPathFromSelfToPosition(targetPos);

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        while (Vector3.Distance(Self.Value.transform.position, targetPos) > distThreshold)
        {
            pathfindingComponent.Value.FindPathFromSelfToPosition(targetPos);
            pathfindingComponent.Value.Pathfind(speed, rotationSpeed);
            return Status.Running;
        }
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

