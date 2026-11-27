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
    public class ForEachPlantTypeNode : EventNodeBase
    {
        public string trigger_PortName;
        public string plantTypeList_PortName;
        public string loopBody_PortName;
        public string currentPlantType_PortName;
        public string currentIndex_PortName;
        public string onCompleted_PortName;
        private EventNodeBase plantTypeListSourceNode;
        private string plantTypeListSourcePort;
        private List<EventNodeBase> loopBodyTargets = new List<EventNodeBase>();
        private List<EventNodeBase> onCompletedTargets = new List<EventNodeBase>();
        private PlantType currentPlantType;
        private int currentIndex;

        public ForEachPlantTypeNode()
        {
        }
        public override void Execute()
        {
            var list = ReadInput<List<PlantType>>(string.IsNullOrEmpty(plantTypeList_PortName) ? "plantTypeList" : plantTypeList_PortName, null)?.ToArray();
            var runtime = Runtime;
            if (runtime == null) return;
            string body = string.IsNullOrEmpty(loopBody_PortName) ? "loopBody" : loopBody_PortName;
            string completed = string.IsNullOrEmpty(onCompleted_PortName) ? "onCompleted" : onCompleted_PortName;
            int index = 0;
            Advance();

            void Advance()
            {
                if (list == null || index >= list.Length)
                {
                    TriggerConnectedNodes(completed);
                    return;
                }
                runtime.ConsumeIteration(this);
                currentIndex = index;
                currentPlantType = list[index++];
                runtime.Continue(this, Advance);
                TriggerConnectedNodes(body);
            }
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[]
            {
                InputPort(string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName),
                InputPort(string.IsNullOrEmpty(plantTypeList_PortName) ? "plantTypeList" : plantTypeList_PortName, PortType.PlantTypeList)
            };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[]
            {
                OutputPort(string.IsNullOrEmpty(loopBody_PortName) ? "loopBody" : loopBody_PortName),
                OutputPort(string.IsNullOrEmpty(currentPlantType_PortName) ? "currentPlantType" : currentPlantType_PortName, PortType.PlantType),
                OutputPort(string.IsNullOrEmpty(currentIndex_PortName) ? "currentIndex" : currentIndex_PortName, PortType.Int),
                OutputPort(string.IsNullOrEmpty(onCompleted_PortName) ? "onCompleted" : onCompleted_PortName)
            };
        }
        public override T GetPortValue<T>(string portName, T defaultValue)
        {
            string ip = string.IsNullOrEmpty(currentIndex_PortName) ? "currentIndex" : currentIndex_PortName;
            if (portName == ip || portName == "索引" || typeof(T) == typeof(int))
                return ConvertValue(currentIndex, defaultValue);
            return ConvertValue(currentPlantType, defaultValue);
        }
        public override void InitializeConnections(EventNodeGraph graph)
        {
            base.InitializeConnections(graph);
        }
    }
}
