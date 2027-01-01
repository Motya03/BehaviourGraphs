using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/PaintingRobbed")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "PaintingRobbed", message: "[Painting] was robbed", category: "Events", id: "fc1ed0b1d605663c49ed154398d92b44")]
public sealed partial class PaintingRobbed : EventChannel<GameObject> { }

