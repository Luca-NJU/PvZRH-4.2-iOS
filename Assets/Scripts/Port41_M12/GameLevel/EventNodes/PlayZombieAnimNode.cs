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
    public class PlayZombieAnimNode : EventNodeBase
    {
        public string animationName = "idle";
        public string trigger_PortName;
        public string zombie_PortName;

        public PlayZombieAnimNode()
        {
        }
        public override void Execute()
        {
            var zombie = ReadInput<Zombie>(string.IsNullOrEmpty(zombie_PortName) ? "zombie" : zombie_PortName, null);
            if (zombie != null && zombie.anim != null && !string.IsNullOrEmpty(animationName))
                zombie.anim.Play(animationName);
            TriggerConnectedNodes("完成");
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[] { new PortDefinition(string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName, PortType.Trigger, PortDirection.Input), new PortDefinition(string.IsNullOrEmpty(zombie_PortName) ? "zombie" : zombie_PortName, PortType.Zombie, PortDirection.Input) };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[] { new PortDefinition("完成", PortType.Trigger, PortDirection.Output) };
        }
        public override int ShowEditorUI(RuntimeNodeUI ui)
        {
            if (ui == null) return 0;
            string current = animationName ?? string.Empty;
            int rows = NodeEditorControls.Text(ui, "动画名", current, v => animationName = v);
            if (ui.valueInputField != null) ui.valueInputField.contentType = TMP_InputField.ContentType.Standard;
            return rows;
        }
    }
}
