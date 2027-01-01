using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsPlanPaitingPossible", story: "[Painting] is active and not [HasPainting]", category: "Conditions", id: "5f23d5d65868a649c613a95aeaf92b4a")]
public partial class IsPlanPaitingPossibleCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Painting;
    [SerializeReference] public BlackboardVariable<bool> HasPainting;

    public override bool IsTrue()
    {
        return Painting.Value.activeSelf && !HasPainting;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
