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
    [SerializeReference] public BlackboardVariable<float> distThreshold;
    [SerializeReference] public BlackboardVariable<float> lastEatTime;

    protected override Status OnStart()
    {
        if (Target.Value == null)
        {
            Debug.Log("No target set");
            return Status.Failure;
        }
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        pathfindingComponent.Value.FindPathFromSelfToPosition(Target.Value.transform.position);
        pathfindingComponent.Value.Pathfind(speed, rotationSpeed);

        float dist = Vector3.Distance(Self.Value.transform.position, Target.Value.transform.position);
        if (dist <= distThreshold)
        {
            EatSheep();
            return Status.Success;
        }
        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
    void EatSheep()
    {
        lastEatTime.Value = Time.time;
        Target.Value.GetComponent<Sheep>().HandleDeath();
    }
}

