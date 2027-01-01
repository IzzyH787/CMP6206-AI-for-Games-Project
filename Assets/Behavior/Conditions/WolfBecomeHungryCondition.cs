using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Wolf Become Hungry", story: "[timeUntilHunger] has passed since [lastEatTime]", category: "Conditions", id: "31a04db395a2f3b90f316bceb958e79b")]
public partial class WolfBecomeHungryCondition : Condition
{
    [SerializeReference] public BlackboardVariable<float> TimeUntilHunger;
    [SerializeReference] public BlackboardVariable<float> LastEatTime;

    public override bool IsTrue()
    {
        return Time.time - LastEatTime.Value > TimeUntilHunger.Value;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
