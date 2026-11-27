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
    public class CreateParticleNode : EventNodeBase
    {
        public string trigger_PortName;
        public string row_PortName;
        public string column_PortName;
        private EventNodeBase rowSourceNode;
        private string rowSourcePort;
        private EventNodeBase columnSourceNode;
        private string columnSourcePort;

        public CreateParticleNode()
        {
        }
        public override void Execute()
        {
            int r = rowSourceNode != null ? rowSourceNode.ReadPortValue(rowSourcePort, 0) : ReadInput(string.IsNullOrEmpty(row_PortName) ? "row" : row_PortName, 0);
            int c = columnSourceNode != null ? columnSourceNode.ReadPortValue(columnSourcePort, 0) : ReadInput(string.IsNullOrEmpty(column_PortName) ? "column" : column_PortName, 0);
            var board = Board.Instance;
            if (board != null && r >= 0 && r < board.roadNum && c >= 0 && c < board.columnNum)
            {
                var manager = ParticleManager.Instance;
                if (manager == null)
                {
                    EventNodeDebug.LogWarning($"[CreateParticleNode] ParticleManager实例不存在，节点ID: {nodeId}");
                }
                else
                {
                    Vector2 position = board.SceneLayout?.CellToWorld(c, r)
                        ?? new Vector2(Lawnf.GetBoxXFromColumn(c), Lawnf.GetBoxYFromRow(r));
                    manager.SetParticle(ParticleType.PeaSplat, position, r);
                }
            }
            TriggerConnectedNodes("完成");
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[] { new PortDefinition(string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName, PortType.Trigger, PortDirection.Input), new PortDefinition(string.IsNullOrEmpty(row_PortName) ? "row" : row_PortName, PortType.Trigger, PortDirection.Input), new PortDefinition(string.IsNullOrEmpty(column_PortName) ? "column" : column_PortName, PortType.Trigger, PortDirection.Input) };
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
