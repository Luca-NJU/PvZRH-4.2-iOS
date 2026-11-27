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
    public class ModifyEventBulletNode : EventSuggestedNode
    {
        private static readonly PortDefinition[] inputs;
        private static readonly PortDefinition[] outputs;
        public EventBulletProperty property;

        public ModifyEventBulletNode()
        {
        }
        public override void Execute()
        {
            var handle = Input<EventBulletHandle>("子弹", null);
            var b = handle != null ? handle.Value : Input<Bullet>("子弹", null);
            float val = Input("数值", 1f);
            if (b != null && Finite(val))
            {
                switch (property)
                {
                    case EventBulletProperty.大小倍率:
                        float s = Mathf.Clamp(val, 0.1f, 10f);
                        b.transform.localScale = new Vector3(s, s, 1f);
                        break;
                    case EventBulletProperty.速度:
                        b.Vx = val;
                        if (b.TryGetComponent<Port41DirectionalBulletMover>(out var speedMover))
                            speedMover.speed = val;
                        else
                            b.StraightSpeed = val;
                        break;
                    case EventBulletProperty.伤害:
                        b.theBulletDamage = Mathf.Max(0, Mathf.RoundToInt(val));
                        break;
                    case EventBulletProperty.方向角度:
                        b.transform.rotation = Quaternion.Euler(0f, 0f, val);
                        if (b.TryGetComponent<Port41DirectionalBulletMover>(out var directionMover))
                            directionMover.direction = b.transform.rotation * (b.isZombieBullet ? Vector2.left : Vector2.right);
                        break;
                }
                Complete(true);
            }
            else
            {
                Complete(false);
            }
        }
        public override PortDefinition[] GetInputPorts() => new[] { InputPort("触发"), InputPort("子弹", PortType.Bullet), InputPort("数值", PortType.Float) };
        public override PortDefinition[] GetOutputPorts() => new[] { OutputPort("完成"), OutputPort("失败") };
        public override int ShowEditorUI(RuntimeNodeUI ui) => NodeEditorControls.Enum(ui, property, value => property = value);
    }
}
