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
    public class PlantTypeListStorageNode : EventNodeBase
    {
        public string trigger_PortName;
        public string list_PortName;
        public string plantType_PortName;
        public string currentList_PortName;
        public string count_PortName;
        public string onComplete_PortName;
        public ListStorageOperation operation;
        public bool initializeEmpty = true;
        private List<PlantType> storedList = new List<PlantType>();

        public override PortDefinition[] GetInputPorts() => new[]
        {
            InputPort(Name(trigger_PortName, "trigger")),
            InputPort(Name(plantType_PortName, "plantType"), PortType.PlantType),
            InputPort(Name(list_PortName, "list"), PortType.PlantTypeList)
        };

        public override PortDefinition[] GetOutputPorts() => new[]
        {
            OutputPort(Name(currentList_PortName, "currentList"), PortType.PlantTypeList),
            OutputPort(Name(count_PortName, "count"), PortType.Int),
            OutputPort(Name(onComplete_PortName, "onComplete"))
        };

        public override void Execute()
        {
            var source = ReadInput<List<PlantType>>(Name(list_PortName, "list"), null);
            if (source != null)
            {
                if (operation == ListStorageOperation.Set)
                    storedList = new List<PlantType>(source);
                else
                    EditList(source);
            }
            TriggerConnectedNodes(Name(onComplete_PortName, "onComplete"));
        }

        private void EditList(List<PlantType> source)
        {
            const PlantType missing = (PlantType)(-1);
            PlantType type = ReadInput(Name(plantType_PortName, "plantType"), missing);
            if (type == missing) return;
            if (operation == ListStorageOperation.Add)
            {
                source.Add(type);
                storedList = new List<PlantType>(source);
            }
            else if (operation == ListStorageOperation.Remove)
            {
                source.RemoveAll(candidate => candidate == type);
                storedList = new List<PlantType>(source);
            }
        }

        public override void OnBoardStart(Board board)
        {
            if (initializeEmpty) storedList = new List<PlantType>();
        }

        public override T GetPortValue<T>(string portName, T defaultValue)
        {
            if (portName == Name(count_PortName, "count") || portName == "列表长度")
                return ConvertValue(storedList.Count, defaultValue);
            if (portName == Name(currentList_PortName, "currentList") || portName == "当前列表")
                return ConvertValue(storedList, defaultValue);
            return defaultValue;
        }

        public override int ShowEditorUI(RuntimeNodeUI ui)
        {
            return NodeEditorControls.Enum(ui, operation, value => operation = value)
                + NodeEditorControls.Text(ui, "缓存", storedList.Count.ToString(), _ => { });
        }

        private static string Name(string configured, string fallback) =>
            string.IsNullOrEmpty(configured) ? fallback : configured;
    }
}
