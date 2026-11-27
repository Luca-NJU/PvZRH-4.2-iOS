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
    public class GetTravelEntryNode : EventNodeBase
    {
        public BuffType buffType;
        public int entryIndex;
        public string trigger_PortName;

        public GetTravelEntryNode()
        {
        }
        public override void Execute()
        {
            if (TravelMgr.Instance != null)
            {
                switch (buffType)
                {
                    case BuffType.AdvancedBuff: TravelMgr.Instance.GetNormalBuff(entryIndex); break;
                    case BuffType.Debuff: TravelMgr.Instance.GetDebuff(entryIndex); break;
                    case BuffType.InvestmentBuff: TravelMgr.Instance.GetInvestBuff((InvestBuff)entryIndex); break;
                    default: TravelMgr.Instance.GetNormalBuff(entryIndex); break;
                }
            }
            TriggerConnectedNodes("完成");
        }
        public override PortDefinition[] GetInputPorts()
        {
            return new[] { new PortDefinition(string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName, PortType.Trigger, PortDirection.Input) };
        }
        public override PortDefinition[] GetOutputPorts()
        {
            return new[] { new PortDefinition("完成", PortType.Trigger, PortDirection.Output) };
        }
        public override int ShowEditorUI(RuntimeNodeUI ui)
        {
            int c = NodeEditorControls.Enum(ui, buffType, value => buffType = value);
            c += NodeEditorControls.Text(ui, "词条ID", entryIndex.ToString(), s =>
            {
                if (int.TryParse(s, out int v)) entryIndex = v;
                else if (InGameText.Instance != null) InGameText.Instance.ShowText("输入不合法", 3f, -400f);
            });
            return c;
        }
    }
}
