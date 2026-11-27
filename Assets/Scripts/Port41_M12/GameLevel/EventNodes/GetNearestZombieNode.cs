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
    public class GetNearestZombieNode : EventNodeBase
    {
        public string row_PortName;
        public string column_PortName;
        public string zombie_PortName;
        private EventNodeBase rowSourceNode;
        private string rowSourcePort;
        private EventNodeBase columnSourceNode;
        private string columnSourcePort;

        public GetNearestZombieNode()
        {
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[]
            {
                InputPort(string.IsNullOrEmpty(row_PortName) ? "row" : row_PortName, PortType.Int),
                InputPort(string.IsNullOrEmpty(column_PortName) ? "column" : column_PortName, PortType.Int),
                InputPort("列（小数）", PortType.Float)
            };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[] { OutputPort(string.IsNullOrEmpty(zombie_PortName) ? "zombie" : zombie_PortName, PortType.Zombie) };
        }
        public override T GetPortValue<T>(string portName, T defaultValue)
        {
            int row = rowSourceNode != null ? rowSourceNode.ReadPortValue(rowSourcePort, 0) : ReadInput(string.IsNullOrEmpty(row_PortName) ? "row" : row_PortName, 0);
            int col = columnSourceNode != null ? columnSourceNode.ReadPortValue(columnSourcePort, 0) : ReadInput(string.IsNullOrEmpty(column_PortName) ? "column" : column_PortName, 0);
            float fracCol = ReadInput("列（小数）", (float)col);
            float x = EventCombatOperations.ColumnX(fracCol, col);
            float y = Mouse.Instance != null ? Mouse.Instance.GetLandY(x, row) : Lawnf.GetBoxYFromRow(row);
            var z = Lawnf.GetNearestZombie(new Vector2(x, y));
            return ConvertValue(z, defaultValue);
        }
        public override void InitializeConnections(EventNodeGraph graph)
        {
            base.InitializeConnections(graph);
        }
    }
}
