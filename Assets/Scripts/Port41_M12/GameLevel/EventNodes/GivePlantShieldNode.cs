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
    public class GivePlantShieldNode : EventNodeBase
    {
        public string trigger_PortName;
        public string plant_PortName;
        public string shieldAmount_PortName;
        private EventNodeBase plantSourceNode;
        private string plantSourcePort;
        private EventNodeBase shieldAmountSourceNode;
        private string shieldAmountSourcePort;

        public GivePlantShieldNode()
        {
        }
        public override void Execute()
        {
            var p = plantSourceNode != null ? plantSourceNode.ReadPortValue<Plant>(plantSourcePort, null) : ReadInput<Plant>(string.IsNullOrEmpty(plant_PortName) ? "plant" : plant_PortName, null);
            if (p == null)
            {
                EventNodeDebug.LogWarning($"[GivePlantShieldNode] 植物对象为空，无法增加护盾，节点ID: {nodeId}");
            }
            else
            {
                float amount = shieldAmountSourceNode != null ? shieldAmountSourceNode.ReadPortValue(shieldAmountSourcePort, 0f) : ReadInput(string.IsNullOrEmpty(shieldAmount_PortName) ? "shieldAmount" : shieldAmount_PortName, 0f);
                p.GetShield(amount);
            }
            TriggerConnectedNodes("完成");
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[]
            {
                InputPort(string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName),
                InputPort(string.IsNullOrEmpty(plant_PortName) ? "plant" : plant_PortName, PortType.Plant),
                InputPort(string.IsNullOrEmpty(shieldAmount_PortName) ? "shieldAmount" : shieldAmount_PortName, PortType.Float)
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
