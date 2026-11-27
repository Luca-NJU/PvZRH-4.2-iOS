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
    public class CreateCherryExplodeNode : EventNodeBase
    {
        public string trigger_PortName;
        public string column_PortName;
        public string row_PortName;
        public string damage_PortName;
        private EventNodeBase columnSourceNode;
        private string columnSourcePort;
        private EventNodeBase rowSourceNode;
        private string rowSourcePort;
        private EventNodeBase damageSourceNode;
        private string damageSourcePort;

        public CreateCherryExplodeNode()
        {
        }
        public override void Execute()
        {
            var board = Board.Instance;
            if (board == null) return;
            int column = ReadInput(string.IsNullOrEmpty(column_PortName) ? "column" : column_PortName, ReadInput("列", 4));
            int row = ReadInput(string.IsNullOrEmpty(row_PortName) ? "row" : row_PortName, ReadInput("行", 2));
            int damage = ReadInput(string.IsNullOrEmpty(damage_PortName) ? "damage" : damage_PortName, ReadInput("伤害", 1800));
            float x = Lawnf.GetBoxXFromColumn(column);
            float y = Mouse.Instance != null ? Mouse.Instance.GetLandY(x, row) : Lawnf.GetBoxYFromRow(row);
            board.boardAction?.CreateCherryExplode(new Vector2(x, y), row, damage: damage);
            TriggerConnectedNodes("完成");
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[]
            {
                InputPort(string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName),
                InputPort(string.IsNullOrEmpty(column_PortName) ? "column" : column_PortName, PortType.Int),
                InputPort(string.IsNullOrEmpty(row_PortName) ? "row" : row_PortName, PortType.Int),
                InputPort(string.IsNullOrEmpty(damage_PortName) ? "damage" : damage_PortName, PortType.Int)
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
