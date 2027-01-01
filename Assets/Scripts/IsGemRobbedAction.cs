using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "IsGemRobbed", story: "[gem] is inactive and [HasGem]", category: "Action/Conditional", id: "40e3b47a896eb66933583057f277b8e4")]
public partial class IsGemRobbedAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Gem;
    [SerializeReference] public BlackboardVariable<bool> HasGem;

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

