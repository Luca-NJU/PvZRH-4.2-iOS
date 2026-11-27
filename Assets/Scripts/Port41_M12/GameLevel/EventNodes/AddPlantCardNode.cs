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
    public class AddPlantCardNode : EventNodeBase
    {
        public PlantType plantType;
        public float cooldown;
        public int cost;
        public bool useDefaultData;
        public string trigger_PortName;
        public string plantType_PortName;
        public string cooldown_PortName;
        public string cost_PortName;
        public string useDefaultData_PortName;
        public string success_PortName;
        public string failed_PortName;
        public string onPlant_PortName;
        public string plantedPlant_PortName;
        private EventNodeBase plantTypeSourceNode;
        private string plantTypeSourcePort;
        private EventNodeBase cooldownSourceNode;
        private string cooldownSourcePort;
        private EventNodeBase costSourceNode;
        private string costSourcePort;
        private EventNodeBase useDefaultDataSourceNode;
        private string useDefaultDataSourcePort;
        private Plant plantedPlant;

        public AddPlantCardNode()
        {
        }
        public override void Execute()
        {
            var pt = plantTypeSourceNode != null ? plantTypeSourceNode.ReadPortValue(plantTypeSourcePort, plantType) : ReadInput(string.IsNullOrEmpty(plantType_PortName) ? "plantType" : plantType_PortName, plantType);
            float cd = cooldownSourceNode != null ? cooldownSourceNode.ReadPortValue(cooldownSourcePort, cooldown) : ReadInput(string.IsNullOrEmpty(cooldown_PortName) ? "cooldown" : cooldown_PortName, cooldown);
            int c = costSourceNode != null ? costSourceNode.ReadPortValue(costSourcePort, cost) : ReadInput(string.IsNullOrEmpty(cost_PortName) ? "cost" : cost_PortName, cost);
            bool useDef = useDefaultDataSourceNode != null ? useDefaultDataSourceNode.ReadPortValue(useDefaultDataSourcePort, useDefaultData) : ReadInput(string.IsNullOrEmpty(useDefaultData_PortName) ? "useDefaultData" : useDefaultData_PortName, useDefaultData);
            var dropped = Lawnf.SetDroppedCard(Vector2.zero, pt, useDef ? 0 : c);
            if (dropped != null)
            {
                if (!useDef && cd > 0f) dropped.fullCD = cd;
                var onPlant = BindAction<Plant>(OnPlant);
                if (onPlant != null) dropped.plantAction += onPlant;
                TriggerPort(string.IsNullOrEmpty(success_PortName) ? "success" : success_PortName);
            }
            else
            {
                TriggerPort(string.IsNullOrEmpty(failed_PortName) ? "failed" : failed_PortName);
            }
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[]
            {
                InputPort(string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName),
                InputPort(string.IsNullOrEmpty(plantType_PortName) ? "plantType" : plantType_PortName, PortType.PlantType),
                InputPort(string.IsNullOrEmpty(cooldown_PortName) ? "cooldown" : cooldown_PortName, PortType.Float),
                InputPort(string.IsNullOrEmpty(cost_PortName) ? "cost" : cost_PortName, PortType.Int),
                InputPort(string.IsNullOrEmpty(useDefaultData_PortName) ? "useDefaultData" : useDefaultData_PortName, PortType.Bool)
            };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[]
            {
                OutputPort(string.IsNullOrEmpty(success_PortName) ? "success" : success_PortName),
                OutputPort(string.IsNullOrEmpty(failed_PortName) ? "failed" : failed_PortName),
                OutputPort(string.IsNullOrEmpty(onPlant_PortName) ? "onPlant" : onPlant_PortName),
                OutputPort(string.IsNullOrEmpty(plantedPlant_PortName) ? "plantedPlant" : plantedPlant_PortName, PortType.Plant)
            };
        }
        public override void OnStageExited() => plantedPlant = null;
        public override void OnRuntimeStopped() => plantedPlant = null;

        public override T GetPortValue<T>(string portName, T defaultValue = default)
        {
            if (portName == (string.IsNullOrEmpty(plantedPlant_PortName) ? "plantedPlant" : plantedPlant_PortName))
                return ConvertValue(plantedPlant, defaultValue);
            return defaultValue;
        }
        public override void InitializeConnections(EventNodeGraph graph)
        {
            base.InitializeConnections(graph);
            if (graph == null) return;
            var ps = graph.GetSourceNodes(nodeId, string.IsNullOrEmpty(plantType_PortName) ? "plantType" : plantType_PortName);
            plantTypeSourceNode = ps.Count > 0 ? ps[0].sourceNode : null; plantTypeSourcePort = ps.Count > 0 ? ps[0].sourcePortName : null;
            var cs = graph.GetSourceNodes(nodeId, string.IsNullOrEmpty(cooldown_PortName) ? "cooldown" : cooldown_PortName);
            cooldownSourceNode = cs.Count > 0 ? cs[0].sourceNode : null; cooldownSourcePort = cs.Count > 0 ? cs[0].sourcePortName : null;
            var ks = graph.GetSourceNodes(nodeId, string.IsNullOrEmpty(cost_PortName) ? "cost" : cost_PortName);
            costSourceNode = ks.Count > 0 ? ks[0].sourceNode : null; costSourcePort = ks.Count > 0 ? ks[0].sourcePortName : null;
            var ds = graph.GetSourceNodes(nodeId, string.IsNullOrEmpty(useDefaultData_PortName) ? "useDefaultData" : useDefaultData_PortName);
            useDefaultDataSourceNode = ds.Count > 0 ? ds[0].sourceNode : null; useDefaultDataSourcePort = ds.Count > 0 ? ds[0].sourcePortName : null;
        }
        private void OnPlant(Plant plant)
        {
            if (plant == null)
            {
                EventNodeDebug.LogWarning($"[AddPlantCardNode] 种植回调：植物对象为空，节点ID: {nodeId}");
                return;
            }
            plantedPlant = plant;
            TriggerPort(string.IsNullOrEmpty(onPlant_PortName) ? "onPlant" : onPlant_PortName);
        }
        private void TriggerPort(string portName) => Runtime?.Trigger(nodeId, portName);
    }
}
