using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Alarm", story: "if [alarm] is on", category: "Conditions", id: "0559d44068782bb4798e5d34fd3c8ee5")]
public partial class AlarmCondition : Condition
{
    [SerializeReference] public BlackboardVariable<bool> Alarm;

    public override bool IsTrue()
    {
        return Alarm;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
