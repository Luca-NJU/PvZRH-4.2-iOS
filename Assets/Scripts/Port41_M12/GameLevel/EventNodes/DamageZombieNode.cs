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
    public class DamageZombieNode : EventNodeBase
    {
        public string trigger_PortName;
        public string zombie_PortName;
        public string damage_PortName;
        private EventNodeBase zombieSourceNode;
        private string zombieSourcePort;
        private EventNodeBase damageSourceNode;
        private string damageSourcePort;

        public DamageZombieNode()
        {
        }
        public override void Execute()
        {
            var z = zombieSourceNode != null ? zombieSourceNode.ReadPortValue<Zombie>(zombieSourcePort, null) : ReadInput<Zombie>(string.IsNullOrEmpty(zombie_PortName) ? "zombie" : zombie_PortName, null);
            if (z == null)
            {
                EventNodeDebug.LogWarning($"[DamageZombieNode] 僵尸对象为空，无法造成伤害，节点ID: {nodeId}");
            }
            else
            {
                int dmg = damageSourceNode != null ? damageSourceNode.ReadPortValue(damageSourcePort, 0) : ReadInput(string.IsNullOrEmpty(damage_PortName) ? "damage" : damage_PortName, 0);
                if (dmg > 0) z.TakeDamage((int)DamageType.Normal, dmg);
            }
            TriggerConnectedNodes("完成");
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[] { new PortDefinition(string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName, PortType.Trigger, PortDirection.Input), new PortDefinition(string.IsNullOrEmpty(zombie_PortName) ? "zombie" : zombie_PortName, PortType.Trigger, PortDirection.Input), new PortDefinition(string.IsNullOrEmpty(damage_PortName) ? "damage" : damage_PortName, PortType.Trigger, PortDirection.Input) };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[] { new PortDefinition("完成", PortType.Trigger, PortDirection.Output) };
        }
        public override void InitializeConnections(EventNodeGraph graph)
        {
            base.InitializeConnections(graph);
        }
    }
}
