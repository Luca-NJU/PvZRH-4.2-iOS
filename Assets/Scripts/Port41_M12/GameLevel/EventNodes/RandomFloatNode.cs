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
    public class RandomFloatNode : EventNodeBase
    {
        public string min_PortName;
        public string max_PortName;
        public string result_PortName;

        public RandomFloatNode()
        {
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[] { new PortDefinition(string.IsNullOrEmpty(min_PortName) ? "min" : min_PortName, PortType.Float, PortDirection.Input), new PortDefinition(string.IsNullOrEmpty(max_PortName) ? "max" : max_PortName, PortType.Float, PortDirection.Input) };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[] { new PortDefinition(string.IsNullOrEmpty(result_PortName) ? "result" : result_PortName, PortType.Float, PortDirection.Output) };
        }
        public override T GetPortValue<T>(string portName, T defaultValue)
        {
            string resultPort = string.IsNullOrEmpty(result_PortName) ? "result" : result_PortName;
            if (portName != resultPort && portName != "随机浮点数") return defaultValue;
            float mn = ReadInput(string.IsNullOrEmpty(min_PortName) ? "min" : min_PortName, 0f);
            float mx = ReadInput(string.IsNullOrEmpty(max_PortName) ? "max" : max_PortName, 1f);
            if (mn > mx) { float tmp = mn; mn = mx; mx = tmp; }
            return ConvertValue(UnityEngine.Random.Range(mn, mx), defaultValue);
        }
    }
}
