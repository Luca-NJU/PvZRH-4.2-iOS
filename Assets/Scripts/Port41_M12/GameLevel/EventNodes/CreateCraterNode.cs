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
    public class CreateCraterNode : EventNodeBase
    {
        public string trigger_PortName;
        public string column_PortName;
        public string row_PortName;
        private EventNodeBase columnSourceNode;
        private string columnSourcePort;
        private EventNodeBase rowSourceNode;
        private string rowSourcePort;

        public CreateCraterNode()
        {
        }
        public override void Execute()
        {
            int c = columnSourceNode != null ? columnSourceNode.ReadPortValue(columnSourcePort, 0) : ReadInput(string.IsNullOrEmpty(column_PortName) ? "column" : column_PortName, 0);
            int r = rowSourceNode != null ? rowSourceNode.ReadPortValue(rowSourcePort, 0) : ReadInput(string.IsNullOrEmpty(row_PortName) ? "row" : row_PortName, 0);
            bool isNight = Board.Instance != null && Board.Instance.isNight;
            GridItem.SetGridItem(c, r, isNight ? GridItemType.CraterNight : GridItemType.CraterDay);
            TriggerConnectedNodes("完成");
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[]
            {
                InputPort(string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName),
                InputPort(string.IsNullOrEmpty(column_PortName) ? "column" : column_PortName, PortType.Int),
                InputPort(string.IsNullOrEmpty(row_PortName) ? "row" : row_PortName, PortType.Int)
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
