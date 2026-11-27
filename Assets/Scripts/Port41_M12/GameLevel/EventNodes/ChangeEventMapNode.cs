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
    public class ChangeEventMapNode : EventSuggestedNode
    {
        private static readonly PortDefinition[] inputs;
        private static readonly PortDefinition[] outputs;
        public SceneType scene;
        private string reason;

        public ChangeEventMapNode()
        {
        }
        public override void Execute()
        {
            var target = Input("地图", scene);
            bool ok = EventMapOperations.TryChange(Board.Instance, target, out reason);
            if (!ok && !string.IsNullOrEmpty(reason)) Reject(reason);
            else Complete(ok);
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[] { InputPort("触发"), InputPort("地图") };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[] { OutputPort("完成"), OutputPort("失败"), OutputPort("原因", PortType.String) };
        }
        public override T GetPortValue<T>(string port, T fallback)
        {
            return port == "原因" ? Result(reason, fallback) : fallback;
        }
        public override int ShowEditorUI(RuntimeNodeUI ui)
        {
            return NodeEditorControls.Enum(ui, scene, value => scene = value);
        }
    }
}
