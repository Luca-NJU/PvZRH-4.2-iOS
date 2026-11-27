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
    public class SetPlantNode : EventNodeBase
    {
        public string trigger_PortName;
        public string column_PortName;
        public string row_PortName;
        public string plantType_PortName;
        public string forcePlant_PortName;
        public string onCreated_PortName;
        public string onCreateFailed_PortName;
        public string plant_PortName;
        private EventNodeBase columnSourceNode;
        private string columnSourcePort;
        private EventNodeBase rowSourceNode;
        private string rowSourcePort;
        private EventNodeBase plantTypeSourceNode;
        private string plantTypeSourcePort;
        private EventNodeBase forcePlantSourceNode;
        private string forcePlantSourcePort;
        private List<EventNodeBase> onCreatedTargets = new List<EventNodeBase>();
        private List<EventNodeBase> onCreateFailedTargets = new List<EventNodeBase>();
        private Plant createdPlant;

        private string ColumnPort => string.IsNullOrEmpty(column_PortName) ? "column" : column_PortName;
        private string RowPort => string.IsNullOrEmpty(row_PortName) ? "row" : row_PortName;
        private string TypePort => string.IsNullOrEmpty(plantType_PortName) ? "plantType" : plantType_PortName;
        private string ForcePort => string.IsNullOrEmpty(forcePlant_PortName) ? "forcePlant" : forcePlant_PortName;
        private string CreatedPort => string.IsNullOrEmpty(onCreated_PortName) ? "onCreated" : onCreated_PortName;
        private string FailedPort => string.IsNullOrEmpty(onCreateFailed_PortName) ? "onCreateFailed" : onCreateFailed_PortName;
        private string PlantPort => string.IsNullOrEmpty(plant_PortName) ? "plant" : plant_PortName;

        public SetPlantNode()
        {
        }
        public override void Execute()
        {
            createdPlant = null;
            var board = Board.Instance;
            int column = ReadInput(ColumnPort, 0);
            int row = ReadInput(RowPort, 0);
            var type = ReadInput(TypePort, PlantType.Peashooter);
            bool forcePlant = ReadInput(ForcePort, false);
            if (board != null && !board.over && board.createPlant != null)
            {
                var instance = board.createPlant.SetPlant(column, row, (int)type,
                    isFreeSet: forcePlant, allowSpecialSeed: true);
                if (instance != null) createdPlant = instance.GetComponent<Plant>();
            }
            TriggerConnectedNodes(createdPlant != null ? CreatedPort : FailedPort);
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[]
            {
                InputPort(string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName),
                InputPort(ColumnPort, PortType.Int),
                InputPort(RowPort, PortType.Int),
                InputPort(TypePort, PortType.PlantType),
                InputPort(ForcePort, PortType.Bool),
            };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[]
            {
                OutputPort(CreatedPort),
                OutputPort(PlantPort, PortType.Plant),
                OutputPort(FailedPort),
            };
        }
        public override T GetPortValue<T>(string portName, T defaultValue)
        {
            return portName == PlantPort && createdPlant != null ? ConvertValue(createdPlant, defaultValue) : defaultValue;
        }
        public override void InitializeConnections(EventNodeGraph graph)
        {
            base.InitializeConnections(graph);
        }
    }
}
