using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsHungry", story: "[isHungry]", category: "Conditions", id: "96fbeae3e4c1190389638696ab4dd1b7")]
public partial class IsHungryCondition : Condition
{
    [SerializeReference] public BlackboardVariable<bool> IsHungry;

    public override bool IsTrue()
    {
        return true;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
