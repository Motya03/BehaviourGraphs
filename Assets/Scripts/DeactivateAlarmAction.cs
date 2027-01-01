using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "deactivate Alarm", story: "deactivate [alarmOn]", category: "Action", id: "2ba201dd1282454c7dbef19e31ec4082")]
public partial class DeactivateAlarmAction : Action
{
    [SerializeReference] public BlackboardVariable<bool> alarmOn;

    protected override Status OnStart()
    {
        alarmOn.Value = false;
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

