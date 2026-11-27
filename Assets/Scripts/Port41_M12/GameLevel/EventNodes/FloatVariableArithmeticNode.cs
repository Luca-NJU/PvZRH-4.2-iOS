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
    public class FloatVariableArithmeticNode : EventSuggestedNode
    {
        private static readonly PortDefinition[] inputs;
        private static readonly PortDefinition[] outputs;
        public EventArithmeticOperation operation;

        public FloatVariableArithmeticNode()
        {
        }
        public override void Execute()
        {
            var node = Input<FloatVariableNode>("变量", null);
            if (node != null)
            {
                float b = Input("操作数", 0f);
                float a = node.Value;
                if (!Finite(a) || !Finite(b)) { Reject("运算值必须有限"); return; }
                float res = a;
                switch (operation)
                {
                    case EventArithmeticOperation.加: res = a + b; break;
                    case EventArithmeticOperation.减: res = a - b; break;
                    case EventArithmeticOperation.乘: res = a * b; break;
                    case EventArithmeticOperation.除: if (Mathf.Approximately(b, 0f)) { Reject("除数不能为0"); return; } res = a / b; break;
                    case EventArithmeticOperation.取余: if (Mathf.Approximately(b, 0f)) { Reject("除数不能为0"); return; } res = a % b; break;
                }
                if (!Finite(res)) { Reject("小数运算溢出，原值保留"); return; }
                node.Value = res;
            }
            Complete(true);
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[] { InputPort("数值A", PortType.Float), InputPort("数值B", PortType.Float) };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[] { OutputPort("结果", PortType.Float), OutputPort("有效", PortType.Bool) };
        }
        public override T GetPortValue<T>(string port, T fallback)
        {
            if (port != "结果" && port != "有效") return fallback;
            float a = Input("数值A", 0f);
            float b = Input("数值B", 0f);
            bool valid = Finite(a) && Finite(b);
            float res = 0f;
            if (valid)
            {
                switch (operation)
                {
                    case EventArithmeticOperation.加: res = a + b; break;
                    case EventArithmeticOperation.减: res = a - b; break;
                    case EventArithmeticOperation.乘: res = a * b; break;
                    case EventArithmeticOperation.除: if (Mathf.Approximately(b, 0f)) valid = false; else res = a / b; break;
                    case EventArithmeticOperation.取余: if (Mathf.Approximately(b, 0f)) valid = false; else res = a % b; break;
                    default: valid = false; break;
                }
            }
            valid = valid && Finite(res);
            if (port == "有效") return Result(valid, fallback);
            return valid ? Result(res, fallback) : fallback;
        }
        public override int ShowEditorUI(RuntimeNodeUI ui)
        {
            return NodeEditorControls.Enum(ui, operation, value => operation = value);
        }
    }
}
