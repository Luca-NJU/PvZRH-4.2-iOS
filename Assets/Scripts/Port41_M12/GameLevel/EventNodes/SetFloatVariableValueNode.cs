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
    public class SetFloatVariableValueNode : EventNodeBase
    {
        public string trigger_PortName;
        public string variable_PortName;
        public string value_PortName;
        public string variableOut_PortName;
        public string onComplete_PortName;
        private FloatVariableNode variableNode;
        private EventNodeBase variableSourceNode;
        private string variableSourcePort;
        private EventNodeBase valueSourceNode;
        private string valueSourcePort;
        private List<EventNodeBase> onCompleteTargets = new List<EventNodeBase>();

        public SetFloatVariableValueNode()
        {
        }
        public override void Execute()
        {
            string vp = string.IsNullOrEmpty(variable_PortName) ? "variable" : variable_PortName;
            string valP = string.IsNullOrEmpty(value_PortName) ? "value" : value_PortName;
            string outDone = string.IsNullOrEmpty(onComplete_PortName) ? "onComplete" : onComplete_PortName;
            variableNode = variableSourceNode != null ? variableSourceNode.ReadPortValue<FloatVariableNode>(variableSourcePort, null) : ReadInput<FloatVariableNode>(vp, null);
            if (variableNode == null)
            {
                EventNodeDebug.LogWarning($"[SetFloatVariableValueNode] 变量节点未连接，节点ID: {nodeId}");
                return;
            }
            float newVal = ReadInput(valP, 0f);
            variableNode.Value = newVal;
            TriggerConnectedNodes(outDone);
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[] { new PortDefinition(string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName, PortType.Trigger, PortDirection.Input), new PortDefinition(string.IsNullOrEmpty(variable_PortName) ? "variable" : variable_PortName, PortType.FloatVariable, PortDirection.Input), new PortDefinition(string.IsNullOrEmpty(value_PortName) ? "value" : value_PortName, PortType.Float, PortDirection.Input) };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[] { new PortDefinition(string.IsNullOrEmpty(variableOut_PortName) ? "variableOut" : variableOut_PortName, PortType.FloatVariable, PortDirection.Output), new PortDefinition(string.IsNullOrEmpty(onComplete_PortName) ? "onComplete" : onComplete_PortName, PortType.Trigger, PortDirection.Output) };
        }
        public override T GetPortValue<T>(string portName, T defaultValue)
        {
            string vo = string.IsNullOrEmpty(variableOut_PortName) ? "variableOut" : variableOut_PortName;
            string vp = string.IsNullOrEmpty(variable_PortName) ? "variable" : variable_PortName;
            if (portName == vo || portName == vp || typeof(T) == typeof(FloatVariableNode))
            {
                var n = variableNode ?? (variableSourceNode != null ? variableSourceNode.ReadPortValue<FloatVariableNode>(variableSourcePort, null) : ReadInput<FloatVariableNode>(vp, null));
                return ConvertValue(n, defaultValue);
            }
            return defaultValue;
        }
        public override void InitializeConnections(EventNodeGraph graph)
        {
            base.InitializeConnections(graph);
        }
    }
}
