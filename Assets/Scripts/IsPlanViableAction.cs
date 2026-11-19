using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "IsPlanViable", story: "[Object] is available and [HasObject]", category: "Action", id: "d8b76cf9f6b5d75f3d824ff6f80c48bd")]
public partial class IsPlanViableAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Object;
    [SerializeReference] public BlackboardVariable<bool> HasObject;

    protected override Status OnStart()
    {

        if(Object.Value.activeSelf && !HasObject)
        {
            return Status.Success;
        }
        else
        {
            return Status.Failure;
        }
        
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

