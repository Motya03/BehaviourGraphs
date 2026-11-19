using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "StealGem", story: "[Agent] steals [Gem] and updates [HasGem]", category: "Action", id: "fbc4097eea7552ba696ea4acf71b3c30")]
public partial class StealGemAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Gem;
    [SerializeReference] public BlackboardVariable<bool> HasGem;

    protected override Status OnStart()
    {

        Gem.Value.SetActive(false);
        HasGem.Value = true;
        
        return Status.Success;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

