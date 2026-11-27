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
    public class CreatePlantCardNode : EventNodeBase
    {
        public string trigger_PortName;
        public string column_PortName;
        public string row_PortName;
        public string plantType_PortName;
        public string onCreated_PortName;
        public string outPlantType_PortName;
        private PlantType createdPlantType;

        public CreatePlantCardNode()
        {
        }
        public override void Execute()
        {
            int col = ReadInput(string.IsNullOrEmpty(column_PortName) ? "column" : column_PortName, 0);
            int row = ReadInput(string.IsNullOrEmpty(row_PortName) ? "row" : row_PortName, 0);
            var plantType = ReadInput(string.IsNullOrEmpty(plantType_PortName) ? "plantType" : plantType_PortName, (PlantType)0);
            var board = Board.Instance;
            if (board == null || col < 0 || col >= board.columnNum || row < 0 || row >= board.roadNum) return;

            float x = Lawnf.GetBoxXFromColumn(col);
            float y = Mouse.Instance != null ? Mouse.Instance.GetLandY(x, row) : Lawnf.GetBoxYFromRow(row);
            if (Lawnf.SetDroppedCard(new Vector2(x, y), plantType, 0) == null) return;

            createdPlantType = plantType;
            TriggerConnectedNodes(string.IsNullOrEmpty(onCreated_PortName) ? "onCreated" : onCreated_PortName);
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[]
            {
                InputPort(string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName),
                InputPort(string.IsNullOrEmpty(column_PortName) ? "column" : column_PortName, PortType.Int),
                InputPort(string.IsNullOrEmpty(row_PortName) ? "row" : row_PortName, PortType.Int),
                InputPort(string.IsNullOrEmpty(plantType_PortName) ? "plantType" : plantType_PortName, PortType.PlantType)
            };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[]
            {
                OutputPort(string.IsNullOrEmpty(onCreated_PortName) ? "onCreated" : onCreated_PortName),
                OutputPort(string.IsNullOrEmpty(outPlantType_PortName) ? "outPlantType" : outPlantType_PortName, PortType.PlantType)
            };
        }
        public override T GetPortValue<T>(string portName, T defaultValue) =>
            portName == (string.IsNullOrEmpty(outPlantType_PortName) ? "outPlantType" : outPlantType_PortName)
                ? ConvertValue(createdPlantType, defaultValue) : defaultValue;
    }
}
