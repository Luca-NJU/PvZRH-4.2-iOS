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
    public class ComparePlantTypeNode : EventNodeBase
    {
        public string plantTypeA_PortName;
        public string plantTypeB_PortName;
        public string equal_PortName;
        private EventNodeBase plantTypeASourceNode;
        private string plantTypeASourcePort;
        private EventNodeBase plantTypeBSourceNode;
        private string plantTypeBSourcePort;

        public ComparePlantTypeNode()
        {
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[]
            {
                InputPort(string.IsNullOrEmpty(plantTypeA_PortName) ? "plantTypeA" : plantTypeA_PortName, PortType.PlantType),
                InputPort(string.IsNullOrEmpty(plantTypeB_PortName) ? "plantTypeB" : plantTypeB_PortName, PortType.PlantType)
            };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[] { OutputPort(string.IsNullOrEmpty(equal_PortName) ? "equal" : equal_PortName, PortType.Bool) };
        }
        public override T GetPortValue<T>(string portName, T defaultValue)
        {
            var a = plantTypeASourceNode != null ? plantTypeASourceNode.ReadPortValue(plantTypeASourcePort, (PlantType)0) : ReadInput(string.IsNullOrEmpty(plantTypeA_PortName) ? "plantTypeA" : plantTypeA_PortName, (PlantType)0);
            var b = plantTypeBSourceNode != null ? plantTypeBSourceNode.ReadPortValue(plantTypeBSourcePort, (PlantType)0) : ReadInput(string.IsNullOrEmpty(plantTypeB_PortName) ? "plantTypeB" : plantTypeB_PortName, (PlantType)0);
            return ConvertValue(a == b, defaultValue);
        }
        public override void InitializeConnections(EventNodeGraph graph)
        {
            base.InitializeConnections(graph);
        }
    }
}
