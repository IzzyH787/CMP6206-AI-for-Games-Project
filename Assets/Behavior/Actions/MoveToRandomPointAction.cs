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
/*    [SerializeReference] public BlackboardVariable<Transform> minBounds;
    [SerializeReference] public BlackboardVariable<Transform> maxBounds;*/
    [SerializeReference] public BlackboardVariable<float> distThreshold;
    [SerializeReference] public BlackboardVariable<float> speed;
    [SerializeReference] public BlackboardVariable<float> rotationSpeed;

    Vector3 targetPos;
    protected override Status OnStart()
    {
        if (/*minBounds.Value == null || maxBounds.Value == null ||*/ pathfindingComponent.Value == null)
            return Status.Failure;

        targetPos = Utilities.RandomWalkablePosition();

        pathfindingComponent.Value.FindPathFromSelfToPosition(targetPos);

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Vector3.Distance(Self.Value.transform.position, targetPos) > distThreshold.Value)
        {
            pathfindingComponent.Value.FindPathFromSelfToPosition(targetPos);
            pathfindingComponent.Value.Pathfind(speed.Value, rotationSpeed.Value);
            return Status.Running;
        }
        else
            targetPos = Utilities.RandomWalkablePosition();
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

