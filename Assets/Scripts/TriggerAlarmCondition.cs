using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Trigger Alarm", story: "[self] enters in the trigger zone", category: "Conditions", id: "c446a41b69ad0eba42711dd025b7d855")]
public partial class TriggerAlarmCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;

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
