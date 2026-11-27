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
    [Serializable]
    public class AddMultipleChoiceOptionNode : EventNodeBase
    {
        public string title;
        public string description;
        public PlantType plantType;
        public ZombieType zombieType;
        public string list_PortName;
        public string title_PortName;
        public string description_PortName;
        public string plantType_PortName;
        public string zombieType_PortName;
        public string optionSelected_PortName;

        public AddMultipleChoiceOptionNode()
        {
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[]
            {
                InputPort(string.IsNullOrEmpty(list_PortName) ? "list" : list_PortName, PortType.GameObject),
                InputPort(string.IsNullOrEmpty(title_PortName) ? "title" : title_PortName, PortType.String),
                InputPort(string.IsNullOrEmpty(description_PortName) ? "description" : description_PortName, PortType.String),
                InputPort(string.IsNullOrEmpty(plantType_PortName) ? "plantType" : plantType_PortName, PortType.PlantType),
                InputPort(string.IsNullOrEmpty(zombieType_PortName) ? "zombieType" : zombieType_PortName, PortType.ZombieType)
            };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[]
            {
                OutputPort(string.IsNullOrEmpty(list_PortName) ? "list" : list_PortName, PortType.GameObject),
                OutputPort(string.IsNullOrEmpty(optionSelected_PortName) ? "optionSelected" : optionSelected_PortName)
            };
        }
        public override T GetPortValue<T>(string portName, T defaultValue = default)
        {
            if (portName != (string.IsNullOrEmpty(list_PortName) ? "list" : list_PortName) && portName != "完成") return defaultValue;

            var received = ReadInput<List<MultipleChoiceOptionData>>(string.IsNullOrEmpty(list_PortName) ? "list" : list_PortName, null);
            var options = received == null ? new List<MultipleChoiceOptionData>() : new List<MultipleChoiceOptionData>(received);
            string optionTitle = ReadInput(string.IsNullOrEmpty(title_PortName) ? "title" : title_PortName, title);
            string optionDescription = ReadInput(string.IsNullOrEmpty(description_PortName) ? "description" : description_PortName, description);
            var optionPlant = ReadInput(string.IsNullOrEmpty(plantType_PortName) ? "plantType" : plantType_PortName, plantType);
            var optionZombie = ReadInput(string.IsNullOrEmpty(zombieType_PortName) ? "zombieType" : zombieType_PortName, zombieType);
            var selected = BindAction(OnOptionClicked);
            UnityAction callback = selected == null ? null : () => selected();
            options.Add(new MultipleChoiceOptionData(optionTitle, optionDescription, callback, optionPlant, optionZombie));
            return ConvertValue(options, defaultValue);
        }
        public override void InitializeConnections(EventNodeGraph graph)
        {
            base.InitializeConnections(graph);
        }
        private void OnOptionClicked()
        {
            TriggerConnectedNodes(string.IsNullOrEmpty(optionSelected_PortName) ? "optionSelected" : optionSelected_PortName);
        }
    }
}
