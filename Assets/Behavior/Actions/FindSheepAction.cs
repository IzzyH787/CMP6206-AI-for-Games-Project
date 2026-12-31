using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using System.Collections.Generic;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Find sheep", story: "Check if sheep visible", category: "Action", id: "45b61b08e570cf68c5ee76b7d54c7c30")]
public partial class FindSheepAction : Action
{
    [SerializeReference] public BlackboardVariable<AISensor> aiSensorComponent;
    [SerializeReference] public BlackboardVariable<List<GameObject>> visibleSheep;

    protected override Status OnStart()
    {
        // Check objects current in wolf's line of sight
        foreach (GameObject _object in aiSensorComponent.Value.ObjectsInSight)
        {
            Debug.Log($"Wolf can see {_object.name} with tag {_object.tag}");
            // Add objects with sheep tag to list
            if (_object.CompareTag("Sheep"))
                visibleSheep.Value.Add(_object);
        }
        Debug.Log($"Visible sheep {visibleSheep.Value}");
        // If none found return failure
        if (visibleSheep.Value.Count == 0)
            return Status.Failure;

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

