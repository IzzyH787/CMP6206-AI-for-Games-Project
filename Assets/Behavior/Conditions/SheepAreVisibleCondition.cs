using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Sheep are visible", story: "Sheep are visible to [sensor]", category: "Conditions", id: "b1f5536cc724f6924be1ea41c41bbaa1")]
public partial class SheepAreVisibleCondition : Condition
{
    [SerializeReference] public BlackboardVariable<AISensor> Sensor;

   // List<GameObject> visibleSheep = new List<GameObject>();
    public override bool IsTrue()
    {
        //visibleSheep.Clear();
        // Check objects current in wolf's line of sight
        foreach (GameObject _object in Sensor.Value.ObjectsInSight)
        {
            // Add objects with sheep tag to list
            if (_object.CompareTag("Sheep"))
                return true;
                //visibleSheep.Add(_object);
        }
        return false;
       // return visibleSheep.Count > 0;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
