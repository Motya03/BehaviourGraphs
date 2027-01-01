using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsPaintingPossible", story: "[Painting] is inactive and not [HasPainting]", category: "Conditions", id: "5385f83b3564154c57cb98a824459c7a")]
public partial class IsPaintingPossibleCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Painting;
    [SerializeReference] public BlackboardVariable<bool> HasPainting;

    public override bool IsTrue()
    {
        return !Painting.Value.activeSelf && !HasPainting;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
