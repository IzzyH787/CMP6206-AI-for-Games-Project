using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Eat Sheep", story: "Agent chase and eat visible sheep", category: "Action", id: "2354d38b66f009d6a371fe2f49353376")]
public partial class EatSheepAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<Pathfinding> pathfindingComponent;
    [SerializeReference] public BlackboardVariable<float> speed;
    [SerializeReference] public BlackboardVariable<float> rotationSpeed;
    [SerializeReference] public BlackboardVariable<float> lastEatTime;
    float distThreshold = 3f;
    bool isEating;

    protected override Status OnStart()
    {
        if (Target.Value == null)
        {
            Debug.Log("No target set");
            return Status.Failure;
        }
        isEating = false;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (isEating)
            return Status.Success;

        float dist = Vector3.Distance(Self.Value.transform.position, Target.Value.transform.position);
        if (dist <= distThreshold)
        {
            Debug.Log("Sheep eaten");
            isEating = true;
            lastEatTime.Value = Time.time;
            Target.Value.GetComponent<Sheep>().UpdateState(SheepState.DEAD);
            return Status.Success;
        }

        Debug.Log("Chasing sheep");
        pathfindingComponent.Value.FindPathFromSelfToPosition(Target.Value.transform.position);
        pathfindingComponent.Value.Pathfind(speed, rotationSpeed);
        return Status.Running;
    }

    protected override void OnEnd()
    {
        isEating = false;
    }
}

