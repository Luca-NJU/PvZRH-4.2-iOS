using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using PlantType = MixData.PlantType;
using Towards = Corner.Towards;
using BulletType = CreateBullet.BulletType;
using Layer = PlaceRule.Layer;
using BoardTag = Board.BoardTag;
using RhythmLevelData = RhythmGame.RhythmLevelData;
using EvolutionConfig = PlantEvolution.PlantEvolutionConfigLoader.EvolutionConfig;
using GameLevel;
using GameLevel.Scene;
using GameLevel.IZ;
using GameLevel.EventNodes;
using GameLevel.OnLine;

namespace GameLevel.EventNodes
{
    [Serializable]
    public class ShowTextNode : EventNodeBase
    {
        public string displayText;
        public float duration;
        public string trigger_PortName;
        public string text_PortName;
        public string duration_PortName;
        private EventNodeBase textSourceNode;
        private string textSourcePort;
        private EventNodeBase durationSourceNode;
        private string durationSourcePort;

        private string TextPort => string.IsNullOrEmpty(text_PortName) ? "text" : text_PortName;
        private string DurationPort => string.IsNullOrEmpty(duration_PortName) ? "duration" : duration_PortName;

        public ShowTextNode()
        {
        }
        public override void Execute()
        {
            string text = ReadInput(TextPort, displayText ?? string.Empty);
            float seconds = ReadInput(DurationPort, duration);
            if (!float.IsNaN(seconds) && !float.IsInfinity(seconds) && !string.IsNullOrEmpty(text))
                InGameText.Instance.ShowText(text, Mathf.Max(0f, seconds));
            TriggerConnectedNodes("完成");
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[]
            {
                InputPort(string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName),
                InputPort(TextPort, PortType.String),
                InputPort(DurationPort, PortType.Float),
            };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[] { new PortDefinition("完成", PortType.Trigger, PortDirection.Output) };
        }
        public override void InitializeConnections(EventNodeGraph graph)
        {
            base.InitializeConnections(graph);
        }
    }
}
