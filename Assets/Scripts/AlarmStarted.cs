using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/AlarmStarted")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "AlarmStarted", message: "[alarmOn] is active", category: "Events", id: "93856060f826faf65cfa1f88fb05caa9")]
public sealed partial class AlarmStarted : EventChannel<bool> { }

