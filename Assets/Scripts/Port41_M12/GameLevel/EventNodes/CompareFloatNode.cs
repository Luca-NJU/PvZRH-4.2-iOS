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
    public class CompareFloatNode : EventNodeBase
    {
        public string valueA_PortName;
        public string valueB_PortName;
        public string greater_PortName;
        public string less_PortName;
        public string equal_PortName;
        private EventNodeBase valueASourceNode;
        private string valueASourcePort;
        private EventNodeBase valueBSourceNode;
        private string valueBSourcePort;

        public CompareFloatNode()
        {
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[]
            {
                InputPort(string.IsNullOrEmpty(valueA_PortName) ? "valueA" : valueA_PortName, PortType.Float),
                InputPort(string.IsNullOrEmpty(valueB_PortName) ? "valueB" : valueB_PortName, PortType.Float)
            };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[]
            {
                OutputPort(string.IsNullOrEmpty(greater_PortName) ? "greater" : greater_PortName, PortType.Bool),
                OutputPort(string.IsNullOrEmpty(less_PortName) ? "less" : less_PortName, PortType.Bool),
                OutputPort(string.IsNullOrEmpty(equal_PortName) ? "equal" : equal_PortName, PortType.Bool)
            };
        }
        public override T GetPortValue<T>(string portName, T defaultValue)
        {
            float a = valueASourceNode != null ? valueASourceNode.ReadPortValue(valueASourcePort, 0f) : ReadInput(string.IsNullOrEmpty(valueA_PortName) ? "valueA" : valueA_PortName, 0f);
            float b = valueBSourceNode != null ? valueBSourceNode.ReadPortValue(valueBSourcePort, 0f) : ReadInput(string.IsNullOrEmpty(valueB_PortName) ? "valueB" : valueB_PortName, 0f);
            string gp = string.IsNullOrEmpty(greater_PortName) ? "greater" : greater_PortName;
            string lp = string.IsNullOrEmpty(less_PortName) ? "less" : less_PortName;
            string ep = string.IsNullOrEmpty(equal_PortName) ? "equal" : equal_PortName;
            if (portName == gp || portName == "大于") return ConvertValue(a > b, defaultValue);
            if (portName == lp || portName == "小于") return ConvertValue(a < b, defaultValue);
            if (portName == ep || portName == "等于") return ConvertValue(Mathf.Approximately(a, b), defaultValue);
            return defaultValue;
        }
        public override void InitializeConnections(EventNodeGraph graph)
        {
            base.InitializeConnections(graph);
        }
    }
}
