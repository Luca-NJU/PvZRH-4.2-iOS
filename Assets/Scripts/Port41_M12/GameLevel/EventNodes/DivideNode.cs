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
    public class DivideNode : EventNodeBase
    {
        public string a_PortName;
        public string b_PortName;
        public string result_PortName;
        private EventNodeBase aSourceNode;
        private string aSourcePort;
        private EventNodeBase bSourceNode;
        private string bSourcePort;

        public DivideNode()
        {
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[]
            {
                InputPort(string.IsNullOrEmpty(a_PortName) ? "a" : a_PortName, PortType.Float),
                InputPort(string.IsNullOrEmpty(b_PortName) ? "b" : b_PortName, PortType.Float)
            };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[] { OutputPort(string.IsNullOrEmpty(result_PortName) ? "result" : result_PortName, PortType.Float) };
        }
        public override T GetPortValue<T>(string portName, T defaultValue)
        {
            if (portName != (string.IsNullOrEmpty(result_PortName) ? "result" : result_PortName)) return defaultValue;
            float divisor = ReadInput(string.IsNullOrEmpty(b_PortName) ? "b" : b_PortName, 0f);
            if (Mathf.Abs(divisor) <= 1e-6f)
            {
                EventNodeDebug.LogWarning($"[DivideNode] 除数为零！返回0，节点ID: {nodeId}");
                return ConvertValue(0f, defaultValue);
            }
            return ConvertValue(ReadInput(string.IsNullOrEmpty(a_PortName) ? "a" : a_PortName, 0f) / divisor, defaultValue);
        }
        public override void InitializeConnections(EventNodeGraph graph)
        {
            base.InitializeConnections(graph);
        }
    }
}
