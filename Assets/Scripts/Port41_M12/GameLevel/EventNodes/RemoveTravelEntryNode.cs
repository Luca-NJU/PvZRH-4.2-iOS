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
    public class RemoveTravelEntryNode : EventSuggestedNode
    {
        private static readonly PortDefinition[] inputs;
        private static readonly PortDefinition[] outputs;
        public EventTravelEntryKind kind;
        private bool removed;

        public RemoveTravelEntryNode()
        {
        }
        public override void Execute()
        {
            removed = false;
            var mgr = TravelMgr.Instance;
            string val = Input("词条", string.Empty);
            if (mgr?.data != null)
            {
                if (kind == EventTravelEntryKind.普通词条 && TryParseEntry<AdvBuff>(mgr, val, out var ab))
                    removed = mgr.data.advBuffs != null && mgr.data.advBuffs.Remove(ab);
                else if (kind == EventTravelEntryKind.究极词条 && TryParseEntry<UltiBuff>(mgr, val, out var ub))
                    removed = mgr.data.ultiBuffs != null && mgr.data.ultiBuffs.Remove(ub);
                else if (kind == EventTravelEntryKind.僵尸词条 && TryParseEntry<TravelDebuff>(mgr, val, out var db))
                    removed = mgr.data.travelDebuffs != null && mgr.data.travelDebuffs.Remove(db);
            }
            Complete(removed);
        }
        public override PortDefinition[] GetInputPorts() => new[] { InputPort("触发"), InputPort("词条", PortType.String) };
        public override PortDefinition[] GetOutputPorts() => new[] { OutputPort("完成"), OutputPort("失败"), OutputPort("已移除", PortType.Bool) };
        public override T GetPortValue<T>(string port, T fallback) => port == "已移除" ? Result(removed, fallback) : fallback;
        public override int ShowEditorUI(RuntimeNodeUI ui) => NodeEditorControls.Enum(ui, kind, value => kind = value);
        private static bool TryParseEntry<T>(TravelMgr manager, string value, out T entry)
        {
            entry = default;
            if (string.IsNullOrWhiteSpace(value)) return false;
            if (int.TryParse(value, out int id))
            {
                entry = (T)Enum.ToObject(typeof(T), id);
                return true;
            }
            if (Enum.TryParse(typeof(T), value, true, out var parsed))
            {
                entry = (T)parsed;
                return true;
            }
            return false;
        }
    }
}
