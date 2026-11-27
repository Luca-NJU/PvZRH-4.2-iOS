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
    public class ShowMultipleChoiceMenuNode : EventNodeBase
    {
        public bool refreshable;
        public int refreshCount;
        public bool cancelable;
        public int windowCount;
        [SerializeField] internal bool closeOnSelection;
        public string trigger_PortName;
        public string options_PortName;
        public string refreshable_PortName;
        public string refreshCount_PortName;
        public string cancelable_PortName;
        public string windowCount_PortName;
        public string actionOnExit_PortName;
        public string actionOnRefresh_PortName;
        private EventNodeBase optionsSourceNode;
        private string optionsSourcePort;
        private EventNodeBase refreshableSourceNode;
        private string refreshableSourcePort;
        private EventNodeBase refreshCountSourceNode;
        private string refreshCountSourcePort;
        private EventNodeBase cancelableSourceNode;
        private string cancelableSourcePort;
        private EventNodeBase windowCountSourceNode;
        private string windowCountSourcePort;
        private EventNodeGraph cachedGraph;

        public ShowMultipleChoiceMenuNode()
        {
        }
        public override void Execute()
        {
            var opts = optionsSourceNode != null ? optionsSourceNode.ReadPortValue<List<MultipleChoiceOptionData>>(optionsSourcePort, null) : ReadInput<List<MultipleChoiceOptionData>>(string.IsNullOrEmpty(options_PortName) ? "options" : options_PortName, null);
            bool refVal = refreshableSourceNode != null ? refreshableSourceNode.ReadPortValue(refreshableSourcePort, refreshable) : ReadInput(string.IsNullOrEmpty(refreshable_PortName) ? "refreshable" : refreshable_PortName, refreshable);
            int refCountVal = refreshCountSourceNode != null ? refreshCountSourceNode.ReadPortValue(refreshCountSourcePort, refreshCount) : ReadInput(string.IsNullOrEmpty(refreshCount_PortName) ? "refreshCount" : refreshCount_PortName, refreshCount);
            bool canVal = cancelableSourceNode != null ? cancelableSourceNode.ReadPortValue(cancelableSourcePort, cancelable) : ReadInput(string.IsNullOrEmpty(cancelable_PortName) ? "cancelable" : cancelable_PortName, cancelable);
            int winVal = windowCountSourceNode != null ? windowCountSourceNode.ReadPortValue(windowCountSourcePort, windowCount) : ReadInput(string.IsNullOrEmpty(windowCount_PortName) ? "windowCount" : windowCount_PortName, windowCount);
            ShowMenu(opts, refVal, refCountVal, canVal, Math.Max(1, winVal));
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[]
            {
                InputPort(string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName),
                InputPort(string.IsNullOrEmpty(options_PortName) ? "options" : options_PortName, PortType.GameObject),
                InputPort(string.IsNullOrEmpty(refreshable_PortName) ? "refreshable" : refreshable_PortName, PortType.Bool),
                InputPort(string.IsNullOrEmpty(refreshCount_PortName) ? "refreshCount" : refreshCount_PortName, PortType.Int),
                InputPort(string.IsNullOrEmpty(cancelable_PortName) ? "cancelable" : cancelable_PortName, PortType.Bool),
                InputPort(string.IsNullOrEmpty(windowCount_PortName) ? "windowCount" : windowCount_PortName, PortType.Int),
            };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[]
            {
                OutputPort(string.IsNullOrEmpty(actionOnExit_PortName) ? "actionOnExit" : actionOnExit_PortName),
                OutputPort(string.IsNullOrEmpty(actionOnRefresh_PortName) ? "actionOnRefresh" : actionOnRefresh_PortName),
            };
        }
        public override void InitializeConnections(EventNodeGraph graph)
        {
            base.InitializeConnections(graph);
            cachedGraph = graph;
            if (graph == null) return;
            var os = graph.GetSourceNodes(nodeId, string.IsNullOrEmpty(options_PortName) ? "options" : options_PortName);
            optionsSourceNode = os.Count > 0 ? os[0].sourceNode : null; optionsSourcePort = os.Count > 0 ? os[0].sourcePortName : null;
            var rs = graph.GetSourceNodes(nodeId, string.IsNullOrEmpty(refreshable_PortName) ? "refreshable" : refreshable_PortName);
            refreshableSourceNode = rs.Count > 0 ? rs[0].sourceNode : null; refreshableSourcePort = rs.Count > 0 ? rs[0].sourcePortName : null;
            var rcs = graph.GetSourceNodes(nodeId, string.IsNullOrEmpty(refreshCount_PortName) ? "refreshCount" : refreshCount_PortName);
            refreshCountSourceNode = rcs.Count > 0 ? rcs[0].sourceNode : null; refreshCountSourcePort = rcs.Count > 0 ? rcs[0].sourcePortName : null;
            var cs = graph.GetSourceNodes(nodeId, string.IsNullOrEmpty(cancelable_PortName) ? "cancelable" : cancelable_PortName);
            cancelableSourceNode = cs.Count > 0 ? cs[0].sourceNode : null; cancelableSourcePort = cs.Count > 0 ? cs[0].sourcePortName : null;
            var ws = graph.GetSourceNodes(nodeId, string.IsNullOrEmpty(windowCount_PortName) ? "windowCount" : windowCount_PortName);
            windowCountSourceNode = ws.Count > 0 ? ws[0].sourceNode : null; windowCountSourcePort = ws.Count > 0 ? ws[0].sourcePortName : null;
        }
        private void OnMenuExit()
        {
            var g = cachedGraph ?? ownerGraph;
            if (g == null) return;
            foreach (var n in g.GetConnectedNodes(nodeId, string.IsNullOrEmpty(actionOnExit_PortName) ? "actionOnExit" : actionOnExit_PortName))
                n?.Run();
        }
        private void OnMenuRefresh()
        {
            var g = cachedGraph ?? ownerGraph;
            if (g == null) return;
            foreach (var n in g.GetConnectedNodes(nodeId, string.IsNullOrEmpty(actionOnRefresh_PortName) ? "actionOnRefresh" : actionOnRefresh_PortName))
                n?.Run();
        }
        private void ShowMenu(List<MultipleChoiceOptionData> options, bool refreshable, int refreshCountValue, bool cancelable, int windowCountValue)
        {
            if (UIResourcesLoader.Push<MultipleChoiceMenu>(UIType.MultipleChoiceMenu, out var menu) == null || menu == null) return;
            menu.SetRefreshable(refreshable, refreshCountValue);
            menu.SetCancelable(cancelable);
            menu.RegisterWindow(windowCountValue);
            menu.ClearOptions();
            if (closeOnSelection && options != null)
            {
                bool selected = false;
                options = options.Where(option => option != null).Select(option => new MultipleChoiceOptionData(
                    option.title, option.text, () =>
                    {
                        if (selected || menu == null) return;
                        selected = true;
                        menu.PopMenu();
                        option.call?.Invoke();
                    }, option.plantType, option.zombieType)).ToList();
            }
            menu.RegisterOptions(options);
            menu.actionOnExit = BindAction(OnMenuExit);
            menu.actionOnRefresh = BindAction(OnMenuRefresh);
        }
    }
}
