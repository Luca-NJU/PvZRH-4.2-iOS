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
    public class PlantSplitNode : EventNodeBase
    {
        public string plant_PortName;
        public string column_PortName;
        public string row_PortName;
        public string plantType_PortName;
        public string health_PortName;
        public string attributeCountdown_PortName;

        public override PortDefinition[] GetInputPorts() =>
            new[] { InputPort(Name(plant_PortName, "plant"), PortType.Plant) };

        public override PortDefinition[] GetOutputPorts() => new[]
        {
            OutputPort(Name(column_PortName, "column"), PortType.Int),
            OutputPort(Name(row_PortName, "row"), PortType.Int),
            OutputPort(Name(plantType_PortName, "plantType"), PortType.PlantType),
            OutputPort(Name(health_PortName, "health"), PortType.Int),
            OutputPort(Name(attributeCountdown_PortName, "attributeCountdown"), PortType.Float)
        };

        public override T GetPortValue<T>(string portName, T defaultValue)
        {
            var plant = ReadInput<Plant>(Name(plant_PortName, "plant"), null);
            if (plant == null)
            {
                EventNodeDebug.LogWarning($"[PlantSplitNode] 植物对象为空，返回默认值，节点ID: {nodeId}");
                return defaultValue;
            }

            if (portName == Name(column_PortName, "column") || portName == "列")
                return ConvertValue(plant.thePlantColumn, defaultValue);
            if (portName == Name(row_PortName, "row") || portName == "行")
                return ConvertValue(plant.thePlantRow, defaultValue);
            if (portName == Name(plantType_PortName, "plantType") || portName == "植物类型")
                return ConvertValue((PlantType)plant.thePlantType, defaultValue);
            if (portName == Name(health_PortName, "health") || portName == "血量" || portName == "植物血量")
                return ConvertValue(plant.thePlantHealth, defaultValue);
            if (portName == Name(attributeCountdown_PortName, "attributeCountdown") || portName == "属性倒计时")
                return ConvertValue(plant.attributeCountdown, defaultValue);
            return defaultValue;
        }

        private static string Name(string configured, string fallback) =>
            string.IsNullOrEmpty(configured) ? fallback : configured;
    }
}
