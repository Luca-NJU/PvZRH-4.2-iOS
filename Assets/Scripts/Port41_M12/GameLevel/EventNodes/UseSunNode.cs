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
    public class UseSunNode : EventNodeBase
    {
        public string trigger_PortName;
        public string sunAmount_PortName;
        public string onSuccess_PortName;
        public string onFailed_PortName;
        private EventNodeBase sunAmountSourceNode;
        private string sunAmountSourcePort;
        private List<EventNodeBase> onSuccessTargets = new List<EventNodeBase>();
        private List<EventNodeBase> onFailedTargets = new List<EventNodeBase>();

        public UseSunNode()
        {
        }
        public override void Execute()
        {
            int amt = sunAmountSourceNode != null ? sunAmountSourceNode.ReadPortValue(sunAmountSourcePort, 0) : ReadInput(string.IsNullOrEmpty(sunAmount_PortName) ? "sunAmount" : sunAmount_PortName, 0);
            var b = Board.Instance;
            float cost = Lawnf.TravelDebuff(37) ? amt * 1.5f : amt;
            if (b != null && !b.over && amt >= 0 && (double)cost <= int.MaxValue && b.theSun >= Mathf.RoundToInt(cost))
            {
                b.UseSun(amt);
                TriggerConnectedNodes(string.IsNullOrEmpty(onSuccess_PortName) ? "onSuccess" : onSuccess_PortName);
            }
            else
            {
                TriggerConnectedNodes(string.IsNullOrEmpty(onFailed_PortName) ? "onFailed" : onFailed_PortName);
            }
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[] { new PortDefinition(string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName, PortType.Trigger, PortDirection.Input), new PortDefinition(string.IsNullOrEmpty(sunAmount_PortName) ? "sunAmount" : sunAmount_PortName, PortType.Int, PortDirection.Input) };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[] { new PortDefinition(string.IsNullOrEmpty(onSuccess_PortName) ? "onSuccess" : onSuccess_PortName, PortType.Trigger, PortDirection.Output), new PortDefinition(string.IsNullOrEmpty(onFailed_PortName) ? "onFailed" : onFailed_PortName, PortType.Trigger, PortDirection.Output) };
        }
        public override void InitializeConnections(EventNodeGraph graph)
        {
            base.InitializeConnections(graph);
            if (graph == null) return;
            var s = graph.GetSourceNodes(nodeId, string.IsNullOrEmpty(sunAmount_PortName) ? "sunAmount" : sunAmount_PortName);
            sunAmountSourceNode = s.Count > 0 ? s[0].sourceNode : null; sunAmountSourcePort = s.Count > 0 ? s[0].sourcePortName : null;
            onSuccessTargets = graph.GetConnectedNodes(nodeId, string.IsNullOrEmpty(onSuccess_PortName) ? "onSuccess" : onSuccess_PortName);
            onFailedTargets = graph.GetConnectedNodes(nodeId, string.IsNullOrEmpty(onFailed_PortName) ? "onFailed" : onFailed_PortName);
        }
    }
}
