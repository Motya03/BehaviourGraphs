using System;
using Unity.Behavior;
using UnityEngine;
using Modifier = Unity.Behavior.Modifier;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Pass", story: "[Painting] is active and not [HasPainting]", category: "Flow/Conditional", id: "34f3045ec5af207ae6d00fe2d0292ab3")]
public partial class PassModifier : Modifier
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

