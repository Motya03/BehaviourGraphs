using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Agent sees", story: "[Agent] sees [object] with [range] meters and [fieldView] degrees", category: "Conditions", id: "7756474432cb28a510a8fa5cb0fed16f")]
public partial class AgentSeesCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Object;
    [SerializeReference] public BlackboardVariable<float> Range;
    [SerializeReference] public BlackboardVariable<float> FieldView;

    public override bool IsTrue()
    {
        if (Agent == null && Object == null) return false;

        Vector3 toObject = Object.Value.transform.position - Agent.Value.transform.position;

        if (toObject.magnitude > Range.Value) return false;

        if (Vector3.Angle(Agent.Value.transform.forward, toObject) > FieldView.Value * 0.5f) return false;

        Vector3 eye = Agent.Value.transform.position + Vector3.up * 1.5f;
        Vector3 targetPoint = Object.Value.transform.position + Vector3.up;
        if (Physics.Linecast(eye, targetPoint, out RaycastHit hit, -0, QueryTriggerInteraction.Ignore) && !hit.transform.IsChildOf(Object.Value.transform)) return false;


        return true;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}