using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "alarm on ", story: "activate [alarmOn]", category: "Action", id: "7119ca5dcc806b682245f4b1da635a3d")]
public partial class AlarmOnAction : Action
{
    [SerializeReference] public BlackboardVariable<bool> alarmOn;

    protected override Status OnStart()
    {
       
            alarmOn.Value = true;
 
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

