using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/GemRobbed")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "GemRobbed", message: "[Gem] was robbed", category: "Events", id: "b3658bfee223b558f27f3d93c8f23f9f")]
public sealed partial class GemRobbed : EventChannel<GameObject> { }

