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
    public class RandomTriggerNode : EventNodeBase
    {
        public string trigger_PortName;
        public string count_PortName;
        public string allowRepeat_PortName;
        public string output_PortName;
        private readonly List<int> availableIndices = new List<int>();

        public RandomTriggerNode()
        {
        }
        public override void Execute()
        {
            int c = ReadInput(string.IsNullOrEmpty(count_PortName) ? "count" : count_PortName, 1);
            bool repeat = ReadInput(string.IsNullOrEmpty(allowRepeat_PortName) ? "allowRepeat" : allowRepeat_PortName, false);
            if (c <= 0) return;
            var targets = OwnerGraph?.GetConnectedNodes(nodeId, string.IsNullOrEmpty(output_PortName) ? "output" : output_PortName);
            if (targets == null || targets.Count == 0) return;
            if (repeat) ExecuteWithRepeat(c, targets);
            else ExecuteWithoutRepeat(c, targets);
        }
        private void ExecuteWithoutRepeat(int count, List<EventNodeBase> outputTargets)
        {
            availableIndices.Clear();
            for (int i = 0; i < outputTargets.Count; i++) availableIndices.Add(i);
            var rng = new System.Random();
            int n = Math.Min(count, availableIndices.Count);
            for (int i = 0; i < n; i++)
            {
                Runtime?.ConsumeIteration(this);
                int pick = rng.Next(availableIndices.Count - i) + i;
                int tmp = availableIndices[i];
                availableIndices[i] = availableIndices[pick];
                availableIndices[pick] = tmp;
                outputTargets[availableIndices[i]]?.Run();
            }
        }
        private void ExecuteWithRepeat(int count, List<EventNodeBase> outputTargets)
        {
            var rng = new System.Random();
            for (int i = 0; i < count; i++)
            {
                Runtime?.ConsumeIteration(this);
                outputTargets[rng.Next(outputTargets.Count)]?.Run();
            }
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[] { new PortDefinition(string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName, PortType.Trigger, PortDirection.Input), new PortDefinition(string.IsNullOrEmpty(allowRepeat_PortName) ? "count" : count_PortName, PortType.Int, PortDirection.Input), InputPort(string.IsNullOrEmpty(allowRepeat_PortName) ? "allowRepeat" : allowRepeat_PortName, PortType.Bool) };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[] { new PortDefinition(string.IsNullOrEmpty(output_PortName) ? "output" : output_PortName, PortType.Trigger, PortDirection.Output) };
        }
    }
}
