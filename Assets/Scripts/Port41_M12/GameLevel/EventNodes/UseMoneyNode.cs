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
    public class UseMoneyNode : EventNodeBase
    {
        public string trigger_PortName;
        public string moneyAmount_PortName;
        public string onSuccess_PortName;
        public string onFailed_PortName;
        private EventNodeBase moneyAmountSourceNode;
        private string moneyAmountSourcePort;
        private List<EventNodeBase> onSuccessTargets = new List<EventNodeBase>();
        private List<EventNodeBase> onFailedTargets = new List<EventNodeBase>();

        public UseMoneyNode()
        {
        }
        public override void Execute()
        {
            int amt = moneyAmountSourceNode != null ? moneyAmountSourceNode.ReadPortValue(moneyAmountSourcePort, 0) : ReadInput(string.IsNullOrEmpty(moneyAmount_PortName) ? "moneyAmount" : moneyAmount_PortName, 0);
            var b = Board.Instance;
            if (b != null && !b.over && amt >= 0 && b.theMoney >= amt)
            {
                b.theMoney -= amt;
                TriggerConnectedNodes(string.IsNullOrEmpty(onSuccess_PortName) ? "onSuccess" : onSuccess_PortName);
            }
            else
            {
                TriggerConnectedNodes(string.IsNullOrEmpty(onFailed_PortName) ? "onFailed" : onFailed_PortName);
            }
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[] { new PortDefinition(string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName, PortType.Trigger, PortDirection.Input), new PortDefinition(string.IsNullOrEmpty(moneyAmount_PortName) ? "moneyAmount" : moneyAmount_PortName, PortType.Int, PortDirection.Input) };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[] { new PortDefinition(string.IsNullOrEmpty(onSuccess_PortName) ? "onSuccess" : onSuccess_PortName, PortType.Trigger, PortDirection.Output), new PortDefinition(string.IsNullOrEmpty(onFailed_PortName) ? "onFailed" : onFailed_PortName, PortType.Trigger, PortDirection.Output) };
        }
        public override void InitializeConnections(EventNodeGraph graph)
        {
            base.InitializeConnections(graph);
            if (graph == null) return;
            var s = graph.GetSourceNodes(nodeId, string.IsNullOrEmpty(moneyAmount_PortName) ? "moneyAmount" : moneyAmount_PortName);
            moneyAmountSourceNode = s.Count > 0 ? s[0].sourceNode : null; moneyAmountSourcePort = s.Count > 0 ? s[0].sourcePortName : null;
            onSuccessTargets = graph.GetConnectedNodes(nodeId, string.IsNullOrEmpty(onSuccess_PortName) ? "onSuccess" : onSuccess_PortName);
            onFailedTargets = graph.GetConnectedNodes(nodeId, string.IsNullOrEmpty(onFailed_PortName) ? "onFailed" : onFailed_PortName);
        }
    }
}
