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
    public class WaveEventNode : EventNodeBase
    {
        public int waveValue;
        public string trigger_PortName;
        public string wave_PortName;

        public WaveEventNode()
        {
        }
        public override void Execute()
        {
            var board = Board.Instance;
            if (board == null)
            {
                EventNodeDebug.LogWarning($"[WaveEventNode] Board.Instance 为 null，无法触发波次事件，节点ID: {nodeId}");
                return;
            }
            waveValue = board.theWave;
            TriggerConnectedNodes("完成");
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[] { new PortDefinition(string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName, PortType.Trigger, PortDirection.Input), new PortDefinition(string.IsNullOrEmpty(wave_PortName) ? "wave" : wave_PortName, PortType.Trigger, PortDirection.Input) };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[] { OutputPort("完成"), OutputPort("波次", PortType.Int) };
        }
        public override T GetPortValue<T>(string portName, T defaultValue) => ConvertValue(waveValue, defaultValue);
    }
}
