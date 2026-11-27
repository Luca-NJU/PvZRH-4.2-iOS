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
    public class DeleteCardByTypeNode : EventNodeBase
    {
        public PlantType plantType;
        public string trigger_PortName;
        public string plantType_PortName;
        public string completed_PortName;
        private EventNodeBase plantTypeSourceNode;
        private string plantTypeSourcePort;
        private EventNodeGraph cachedGraph;

        public DeleteCardByTypeNode()
        {
        }
        public override void Execute()
        {
            var pt = plantTypeSourceNode != null ? plantTypeSourceNode.ReadPortValue(plantTypeSourcePort, plantType) : ReadInput(string.IsNullOrEmpty(plantType_PortName) ? "plantType" : plantType_PortName, plantType);
            EventCardOperations.DeletePlantCards(pt);
            TriggerCompletedPort();
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[] { new PortDefinition(string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName, PortType.Trigger, PortDirection.Input), new PortDefinition(string.IsNullOrEmpty(plantType_PortName) ? "plantType" : plantType_PortName, PortType.PlantType, PortDirection.Input) };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[] { new PortDefinition(string.IsNullOrEmpty(completed_PortName) ? "completed" : completed_PortName, PortType.Trigger, PortDirection.Output) };
        }
        public override void InitializeConnections(EventNodeGraph graph)
        {
            base.InitializeConnections(graph);
            cachedGraph = graph;
            if (graph == null) return;
            var ps = graph.GetSourceNodes(nodeId, string.IsNullOrEmpty(plantType_PortName) ? "plantType" : plantType_PortName);
            plantTypeSourceNode = ps.Count > 0 ? ps[0].sourceNode : null; plantTypeSourcePort = ps.Count > 0 ? ps[0].sourcePortName : null;
        }
        private void TriggerCompletedPort()
        {
            var g = cachedGraph ?? ownerGraph;
            if (g == null) return;
            foreach (var n in g.GetConnectedNodes(nodeId, string.IsNullOrEmpty(completed_PortName) ? "completed" : completed_PortName))
                n?.Run();
        }
    }
}
