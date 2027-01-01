using System;
using Unity.Behavior;
using UnityEngine;
using Composite = Unity.Behavior.Composite;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "PrioritySelector", story: "Execute children based on priority", category: "Flow", id: "b0854e129f5538f1b8dbe9edf6b88c2b")]
public partial class PrioritySelectorSequence : Composite
{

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

