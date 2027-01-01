using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.InputSystem;
using Action = Unity.Behavior.Action;
using Random = UnityEngine.Random;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Move to Random Point", story: "[Self] moves to random point in bounds", category: "Action", id: "82b96ac327e00abebf47449cd9553708")]
public partial class MoveToRandomPointAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<Pathfinding> pathfindingComponent;
    [SerializeReference] public BlackboardVariable<AISensor> aiSensorComponent;
    [SerializeReference] public BlackboardVariable<float> distThreshold;
    [SerializeReference] public BlackboardVariable<float> speed;
    [SerializeReference] public BlackboardVariable<float> rotationSpeed;
    [SerializeReference] public BlackboardVariable<bool> isHungry;


    Vector3 targetPos;
    protected override Status OnStart()
    {
        if (pathfindingComponent.Value == null)
            return Status.Failure;

        targetPos = Utilities.RandomWalkablePosition();

        pathfindingComponent.Value.FindPathFromSelfToPosition(targetPos);

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (ShouldAbort())
        {
            return Status.Failure;
        }
        if (Vector3.Distance(Self.Value.transform.position, targetPos) > distThreshold.Value)
        {
            pathfindingComponent.Value.Pathfind(speed.Value, rotationSpeed.Value);

            // Prevent getting stuck
            if (pathfindingComponent.Value.currentPathToFollow.Count > 0)
                return Status.Running;
        }

        return Status.Success; // Completes once destination reached
    }

    protected override void OnEnd()
    {
    }
    bool ShouldAbort()
    {
        bool canSeeSheep = false;
        foreach (GameObject _object in aiSensorComponent.Value.ObjectsInSight)
        {
            if (_object.CompareTag("Sheep"))
                canSeeSheep = true;
        }

        return isHungry && canSeeSheep;
    }
}

