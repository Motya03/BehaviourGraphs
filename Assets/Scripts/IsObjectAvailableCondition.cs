using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsObjectAvailable", story: "[Object] is available", category: "Conditions", id: "b0f3b15e5785ab518380083f462dc789")]
public partial class IsObjectAvailableCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Object;

    public override bool IsTrue()
    {

        return Object.Value.activeSelf;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
