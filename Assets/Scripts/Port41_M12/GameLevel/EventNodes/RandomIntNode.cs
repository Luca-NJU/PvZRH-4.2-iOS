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
    public class RandomIntNode : EventNodeBase
    {
        public string min_PortName;
        public string max_PortName;
        public string result_PortName;

        public RandomIntNode()
        {
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[] { new PortDefinition(string.IsNullOrEmpty(min_PortName) ? "min" : min_PortName, PortType.Int, PortDirection.Input), new PortDefinition(string.IsNullOrEmpty(max_PortName) ? "max" : max_PortName, PortType.Int, PortDirection.Input) };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[] { new PortDefinition(string.IsNullOrEmpty(result_PortName) ? "result" : result_PortName, PortType.Int, PortDirection.Output) };
        }
        public override T GetPortValue<T>(string portName, T defaultValue)
        {
            string resultPort = string.IsNullOrEmpty(result_PortName) ? "result" : result_PortName;
            if (portName != resultPort && portName != "随机整数") return defaultValue;
            int mn = ReadInput(string.IsNullOrEmpty(min_PortName) ? "min" : min_PortName, 0);
            int mx = ReadInput(string.IsNullOrEmpty(max_PortName) ? "max" : max_PortName, 100);
            if (mn > mx) { int tmp = mn; mn = mx; mx = tmp; }
            if (mx != int.MaxValue)
                return ConvertValue(UnityEngine.Random.Range(mn, mx + 1), defaultValue);

            // The exclusive upper bound cannot represent int.MaxValue + 1.
            long count = (long)mx - mn + 1;
            long limit = (1L << 32) / count * count;
            long bits;
            do
            {
                bits = ((long)UnityEngine.Random.Range(0, 65536) << 16)
                    | (uint)UnityEngine.Random.Range(0, 65536);
            } while (bits >= limit);
            return ConvertValue((int)(mn + bits % count), defaultValue);
        }
    }
}
