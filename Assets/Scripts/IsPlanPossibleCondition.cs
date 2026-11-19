using System;
using Unity.Behavior;
using UnityEditor.Rendering;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsPlanPossible", story: "[Gem] is active and not [HasGem]", category: "Conditions", id: "42f9b22a925508b64dd13ad210b92e4e")]
public partial class IsPlanPossibleCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Gem;
    [SerializeReference] public BlackboardVariable<bool> HasGem;

    public override bool IsTrue()
    {
        return Gem.Value.activeSelf && !HasGem;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
