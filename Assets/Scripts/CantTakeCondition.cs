using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(
    name: "Cant Take",
    story: "[Gem] is not active and [HasGem] false",
    category: "Conditions",
    id: "ce0566300eab1fa9e2437a6c573f2693")]
public partial class CantTakeCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Gem;
    [SerializeReference] public BlackboardVariable<bool> HasGem;

    public override bool IsTrue()
    {
        Debug.Log($"Gem reference: {Gem.Value}");
        return Gem.Value != null &&
               !Gem.Value.activeInHierarchy &&
               !HasGem.Value;
        
        
    }

    public override void OnStart() { }

    public override void OnEnd() { }
}