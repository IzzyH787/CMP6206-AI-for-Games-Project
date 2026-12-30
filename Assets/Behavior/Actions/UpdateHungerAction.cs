using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Unity.VisualScripting;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Update Hunger", story: "Update Hunger state", category: "Action", id: "9a40095944636a274c158da4d3aca278")]
public partial class UpdateHungerAction : Action
{
    [SerializeReference] public BlackboardVariable<bool> isHungry;
    [SerializeReference] public BlackboardVariable<float> lastEatTime;
    [SerializeReference] public BlackboardVariable<float> timeUntilHunger;
    protected override Status OnStart()
    {
        // Check to ensure wolf set up correctly
        if (timeUntilHunger.Value == 0)
        {
            Debug.Log("Hunger delay not set up");
            return Status.Failure;
        }

        isHungry.Value = Time.time - lastEatTime.Value >= timeUntilHunger.Value; // Update hunger state
        Debug.Log($"Wolf is hungry: {isHungry.Value}");
        return Status.Success;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

