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
    public class ForEachPlantNode : EventNodeBase
    {
        public string trigger_PortName;
        public string plantList_PortName;
        public string loopBody_PortName;
        public string currentPlant_PortName;
        public string currentIndex_PortName;
        public string onCompleted_PortName;
        private EventNodeBase plantListSourceNode;
        private string plantListSourcePort;
        private List<EventNodeBase> loopBodyTargets = new List<EventNodeBase>();
        private List<EventNodeBase> onCompletedTargets = new List<EventNodeBase>();
        private Plant currentPlant;
        private int currentIndex;

        public ForEachPlantNode()
        {
        }
        public override void Execute()
        {
            var list = ReadInput<List<Plant>>(string.IsNullOrEmpty(plantList_PortName) ? "plantList" : plantList_PortName, null)?.ToArray();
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
                currentPlant = list[index++];
                runtime.Continue(this, Advance);
                TriggerConnectedNodes(body);
            }
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[]
            {
                InputPort(string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName),
                InputPort(string.IsNullOrEmpty(plantList_PortName) ? "plantList" : plantList_PortName, PortType.PlantList)
            };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[]
            {
                OutputPort(string.IsNullOrEmpty(loopBody_PortName) ? "loopBody" : loopBody_PortName),
                OutputPort(string.IsNullOrEmpty(currentPlant_PortName) ? "currentPlant" : currentPlant_PortName, PortType.Plant),
                OutputPort(string.IsNullOrEmpty(currentIndex_PortName) ? "currentIndex" : currentIndex_PortName, PortType.Int),
                OutputPort(string.IsNullOrEmpty(onCompleted_PortName) ? "onCompleted" : onCompleted_PortName)
            };
        }
        public override T GetPortValue<T>(string portName, T defaultValue)
        {
            string ip = string.IsNullOrEmpty(currentIndex_PortName) ? "currentIndex" : currentIndex_PortName;
            if (portName == ip || portName == "索引" || typeof(T) == typeof(int))
                return ConvertValue(currentIndex, defaultValue);
            return ConvertValue(currentPlant, defaultValue);
        }
        public override void InitializeConnections(EventNodeGraph graph)
        {
            base.InitializeConnections(graph);
        }
    }
}
