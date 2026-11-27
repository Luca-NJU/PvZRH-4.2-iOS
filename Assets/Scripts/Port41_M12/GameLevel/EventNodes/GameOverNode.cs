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
    public class GameOverNode : EventNodeBase
    {
        public string trigger_PortName;
        public string reason_PortName;
        private EventNodeBase reasonSourceNode;
        private string reasonSourcePort;

        public GameOverNode()
        {
        }
        public override void Execute()
        {
            string reason = reasonSourceNode != null ? reasonSourceNode.ReadPortValue(reasonSourcePort, string.Empty) : ReadInput(string.IsNullOrEmpty(reason_PortName) ? "reason" : reason_PortName, string.Empty);
            if (string.IsNullOrEmpty(reason)) UIMgr.EnterLoseMenu();
            else UIMgr.EnterLoseMenu(reason);
            TriggerConnectedNodes("完成");
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[] { new PortDefinition(string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName, PortType.Trigger, PortDirection.Input), new PortDefinition(string.IsNullOrEmpty(reason_PortName) ? "reason" : reason_PortName, PortType.Trigger, PortDirection.Input) };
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
