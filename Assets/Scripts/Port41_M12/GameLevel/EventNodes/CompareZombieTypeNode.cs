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
    public class CompareZombieTypeNode : EventNodeBase
    {
        public string zombieTypeA_PortName;
        public string zombieTypeB_PortName;
        public string equal_PortName;
        private EventNodeBase zombieTypeASourceNode;
        private string zombieTypeASourcePort;
        private EventNodeBase zombieTypeBSourceNode;
        private string zombieTypeBSourcePort;

        public CompareZombieTypeNode()
        {
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[]
            {
                InputPort(string.IsNullOrEmpty(zombieTypeA_PortName) ? "zombieTypeA" : zombieTypeA_PortName, PortType.ZombieType),
                InputPort(string.IsNullOrEmpty(zombieTypeB_PortName) ? "zombieTypeB" : zombieTypeB_PortName, PortType.ZombieType)
            };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[] { OutputPort(string.IsNullOrEmpty(equal_PortName) ? "equal" : equal_PortName, PortType.Bool) };
        }
        public override T GetPortValue<T>(string portName, T defaultValue)
        {
            var a = zombieTypeASourceNode != null ? zombieTypeASourceNode.ReadPortValue(zombieTypeASourcePort, (ZombieType)0) : ReadInput(string.IsNullOrEmpty(zombieTypeA_PortName) ? "zombieTypeA" : zombieTypeA_PortName, (ZombieType)0);
            var b = zombieTypeBSourceNode != null ? zombieTypeBSourceNode.ReadPortValue(zombieTypeBSourcePort, (ZombieType)0) : ReadInput(string.IsNullOrEmpty(zombieTypeB_PortName) ? "zombieTypeB" : zombieTypeB_PortName, (ZombieType)0);
            return ConvertValue(a == b, defaultValue);
        }
        public override void InitializeConnections(EventNodeGraph graph)
        {
            base.InitializeConnections(graph);
        }
    }
}
