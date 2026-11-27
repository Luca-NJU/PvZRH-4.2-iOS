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
    public class CreateDoomShroomEffectNode : EventNodeBase
    {
        public string trigger_PortName;
        public string column_PortName;
        public string row_PortName;
        public string damage_PortName;
        public string setPit_PortName;
        private EventNodeBase columnSourceNode;
        private string columnSourcePort;
        private EventNodeBase rowSourceNode;
        private string rowSourcePort;
        private EventNodeBase damageSourceNode;
        private string damageSourcePort;
        private EventNodeBase setPitSourceNode;
        private string setPitSourcePort;

        public CreateDoomShroomEffectNode()
        {
        }
        public override void Execute()
        {
            var board = Board.Instance;
            if (board == null) return;
            int column = ReadInput(string.IsNullOrEmpty(column_PortName) ? "column" : column_PortName, ReadInput("列", 4));
            int row = ReadInput(string.IsNullOrEmpty(row_PortName) ? "row" : row_PortName, ReadInput("行", 2));
            int damage = ReadInput(string.IsNullOrEmpty(damage_PortName) ? "damage" : damage_PortName, ReadInput("伤害", 1800));
            bool setPit = ReadInput(string.IsNullOrEmpty(setPit_PortName) ? "setPit" : setPit_PortName, true);
            board.boardAction?.SetDoom(column, row, setPit, damage: damage);
            TriggerConnectedNodes("完成");
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[]
            {
                InputPort(string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName),
                InputPort(string.IsNullOrEmpty(column_PortName) ? "column" : column_PortName, PortType.Int),
                InputPort(string.IsNullOrEmpty(row_PortName) ? "row" : row_PortName, PortType.Int),
                InputPort(string.IsNullOrEmpty(damage_PortName) ? "damage" : damage_PortName, PortType.Int),
                InputPort(string.IsNullOrEmpty(setPit_PortName) ? "setPit" : setPit_PortName, PortType.Bool)
            };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[] { new PortDefinition("完成", PortType.Trigger, PortDirection.Output) };
        }
        public override void InitializeConnections(EventNodeGraph graph)
        {
            base.InitializeConnections(graph);
        }
    }
}
