using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Find Dead Sheep", story: "Check if dead sheep visible", category: "Action", id: "c61109d0ef406eee3e7f4256fd16187d")]
public partial class FindDeadSheepAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> target;
    [SerializeReference] public BlackboardVariable<List<GameObject>> visibleSheep;
    GameObject nearestSheep;
    float nearestDistance = float.MaxValue;
    int deadSheep = 0;

    protected override Status OnStart()
    {
        foreach (GameObject _sheep in visibleSheep.Value) 
        { 
            if (_sheep.GetComponent<Sheep>().state == SheepState.DEAD)
            {
                deadSheep++;
                float dist = Vector3.Distance(Self.Value.transform.position, _sheep.transform.position);
                // If this is the new nearest dead sheep
                if (dist < nearestDistance)
                {
                    nearestDistance = dist;
                    nearestSheep = _sheep;
                }
            }
        }
        if (deadSheep == 0)
            return Status.Failure;

        target.Value = nearestSheep;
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

