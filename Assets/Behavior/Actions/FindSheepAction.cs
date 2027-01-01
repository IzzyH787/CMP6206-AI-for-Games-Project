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
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<AISensor> aiSensorComponent;
    [SerializeReference] public BlackboardVariable<SheepFlockManager> sheepFlockManager;
    [SerializeReference] public BlackboardVariable<List<GameObject>> visibleSheep;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    float nearestDist =float.MaxValue;
    GameObject nearestSheep;

    protected override Status OnStart()
    {

        if (sheepFlockManager == null || aiSensorComponent == null)
        {
            Debug.Log("Find sheep action vars not set up");
            return Status.Failure;
        }

        visibleSheep.Value.Clear();
        nearestDist = float.MaxValue;
        nearestSheep = null;

        // Check objects current in wolf's line of sight
        foreach (GameObject _object in aiSensorComponent.Value.ObjectsInSight)
        {
            // Add objects with sheep tag to list
            if (_object.CompareTag("Sheep"))
                visibleSheep.Value.Add(_object);
        }

        Debug.Log($"Visible sheep {visibleSheep.Value.Count}");
        // If none found return failure
        if (visibleSheep.Value.Count == 0)
            return Status.Failure;

        // Get nearest sheep
        foreach (GameObject _sheep in visibleSheep.Value)
        {
            float dist = Vector3.Distance(_sheep.transform.position, Self.Value.transform.position);
            if (dist < nearestDist)
            {
                nearestDist = dist;
                nearestSheep = _sheep;
            }
        }

        if (nearestSheep == null)
        {
            Debug.Log("No nearest sheep found");
            return Status.Failure;
        }
        Target.Value = nearestSheep;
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

