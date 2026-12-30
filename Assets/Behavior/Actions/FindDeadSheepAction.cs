using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Find Dead Sheep", story: "Check if dead sheep visible", category: "Action", id: "c61109d0ef406eee3e7f4256fd16187d")]
public partial class FindDeadSheepAction : Action
{

    protected override Status OnStart()
    {
        // Sphere cast from wolf at distance 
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

