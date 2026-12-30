using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Wolf Is Hungry", story: "Agent is hungry", category: "Conditions", id: "546ce4d25fa36fef290c2710267e6bb6")]
public partial class WolfIsHungryCondition : Condition
{
    [SerializeReference] public BlackboardVariable<bool> isHungry;

    public override bool IsTrue()
    {
        return isHungry;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
