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
    public class CreateZombieNode : EventNodeBase
    {
        public string trigger_PortName;
        public string row_PortName;
        public string zombieType_PortName;
        public string isMindControlled_PortName;
        public string column_PortName;
        public string onCreated_PortName;
        public string zombie_PortName;
        private EventNodeBase rowSourceNode;
        private string rowSourcePort;
        private EventNodeBase zombieTypeSourceNode;
        private string zombieTypeSourcePort;
        private EventNodeBase isMindControlledSourceNode;
        private string isMindControlledSourcePort;
        private EventNodeBase columnSourceNode;
        private string columnSourcePort;
        private List<EventNodeBase> onCreatedTargets = new List<EventNodeBase>();
        private Zombie createdZombie;

        public CreateZombieNode()
        {
        }
        public override void Execute()
        {
            createdZombie = null;
            var board = Board.Instance;
            if (board == null || board.createZombie == null || Runtime?.TrySpawnBudget() != true) return;
            int row = ReadInput(string.IsNullOrEmpty(row_PortName) ? "row" : row_PortName, ReadInput("行", 0));
            int column = ReadInput(string.IsNullOrEmpty(column_PortName) ? "column" : column_PortName, 0);
            var type = ReadInput(string.IsNullOrEmpty(zombieType_PortName) ? "zombieType" : zombieType_PortName, (ZombieType)0);
            bool mindControlled = ReadInput(string.IsNullOrEmpty(isMindControlled_PortName) ? "isMindControlled" : isMindControlled_PortName, false);
            float fractionalColumn = ReadInput("列（小数）", float.NaN);
            float x = EventCombatOperations.ColumnX(fractionalColumn, column);
            var zombie = board.createZombie.SpawnCombatZombie(row, (int)type, x, mindControlled);
            if (zombie != null && zombie.TryGetComponent(out createdZombie))
                TriggerConnectedNodes(string.IsNullOrEmpty(onCreated_PortName) ? "onCreated" : onCreated_PortName);
            else
                EventNodeDebug.LogWarning($"[CreateZombieNode] 创建僵尸失败，类型：{type}，行：{row}，节点ID: {nodeId}");
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[]
            {
                InputPort(string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName),
                InputPort(string.IsNullOrEmpty(zombieType_PortName) ? "zombieType" : zombieType_PortName, PortType.ZombieType),
                InputPort(string.IsNullOrEmpty(row_PortName) ? "row" : row_PortName, PortType.Int),
                InputPort(string.IsNullOrEmpty(column_PortName) ? "column" : column_PortName, PortType.Int),
                InputPort(string.IsNullOrEmpty(isMindControlled_PortName) ? "isMindControlled" : isMindControlled_PortName, PortType.Bool),
                InputPort("列（小数）", PortType.Float)
            };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[]
            {
                OutputPort(string.IsNullOrEmpty(onCreated_PortName) ? "onCreated" : onCreated_PortName),
                OutputPort(string.IsNullOrEmpty(zombie_PortName) ? "zombie" : zombie_PortName, PortType.Zombie)
            };
        }
        public override T GetPortValue<T>(string portName, T defaultValue)
        {
            return portName == (string.IsNullOrEmpty(zombie_PortName) ? "zombie" : zombie_PortName) && createdZombie != null
                ? ConvertValue(createdZombie, defaultValue) : defaultValue;
        }
        public override void InitializeConnections(EventNodeGraph graph)
        {
            base.InitializeConnections(graph);
        }
    }
}
