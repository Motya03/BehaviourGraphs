using System;
using Unity.Behavior;
using UnityEngine;
using Modifier = Unity.Behavior.Modifier;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "cond", story: "[Painting] is active and not [HasPainting]", category: "Action/Conditional", id: "6ac5035bf891a749e9f0210eefaad529")]
public partial class CondModifier : Modifier
{
    [SerializeReference] public BlackboardVariable<GameObject> Painting;
    [SerializeReference] public BlackboardVariable<bool> HasPainting;

    protected override Status OnStart()
    {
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

