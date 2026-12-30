using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Hunger Check", story: "Hunger check", category: "Action", id: "38fac4b7ddecdc8b94e8f66fb8dfa2e6")]
public partial class HungerCheckAction : Action
{
    [SerializeReference] public BlackboardVariable<bool> isHungry;

    protected override Status OnStart()
    {
        if (isHungry)
            return Status.Success;

        return Status.Failure;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

