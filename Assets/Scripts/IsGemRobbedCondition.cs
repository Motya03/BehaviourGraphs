using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsPlanImpossible", story: "[Gem] is inactive and not [HasGem]", category: "Conditions", id: "e8e74ae4f2ec4b0d9bf534ef8690847a")]
public partial class IsGemRobbedCondition : Condition
{
    
    [SerializeReference] public BlackboardVariable<bool> HasGem;
    [SerializeReference] public BlackboardVariable<GameObject> Gem;

    public override bool IsTrue()
    {
        return !Gem.Value.activeSelf && !HasGem;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
