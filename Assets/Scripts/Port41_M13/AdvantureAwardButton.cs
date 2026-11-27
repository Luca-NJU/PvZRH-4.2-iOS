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
using UnityEngine.Networking;
using UnityEngine.Pool;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using SortingGroup = UnityEngine.Rendering.SortingGroup;
using SkeletonRenderer = Spine.Unity.SkeletonRenderer;
using PlantType = MixData.PlantType;
using Towards = Corner.Towards;
using BulletType = CreateBullet.BulletType;
using Layer = PlaceRule.Layer;
using BoardTag = Board.BoardTag;
using RhythmLevelData = RhythmGame.RhythmLevelData;
using EvolutionConfig = PlantEvolution.PlantEvolutionConfigLoader.EvolutionConfig;
using RouteConfig = PlantEvolution.PlantEvolutionConfigLoader.RouteConfig;
using StageConfig = PlantEvolution.PlantEvolutionConfigLoader.StageConfig;
using NumberField = GameLevel.EventNodes.EventDataEditorWindow.NumberField;
using AlmanacDataLoader = AlmanacData.AlmanacDataLoader;
using GameLevel;
using GameLevel.Scene;
using GameLevel.IZ;
using GameLevel.EventNodes;
using GameLevel.OnLine;
using GameLevel.Abyss;
using GameLevel.RogueShooting;
using Core.RightMenu;
using RhythmGame;
using RhythmGameEditor;
using ZenGarden;
using OpenBLive.Runtime;
using AutoChess;
using UI;
using ButtonState = MainMenu.ButtonState;
using Product = HoverGardenPanel.Product;
using TaskType = TreasureTask.TaskType;
using ItemGainEffect = TravelRogueManager.ItemGainEffect;

public class AdvantureAwardButton : TheButton
{
    public AdvantureLevel level;
    public MissionResult result;
    private TextMeshProUGUI textMesh;

    public AdvantureAwardButton()
    {
    }
    private void Awake()
    {
        textMesh = GetComponentInChildren<TextMeshProUGUI>(true);
    }
    public void UpdateText()
    {
        if (textMesh == null) textMesh = GetComponentInChildren<TextMeshProUGUI>(true);
        if (textMesh == null) return;
        var data = AdvantureConfig.data;
        bool active = data != null && data.GetResult(level, result);
        string title = level.ToString();
        string desc = string.Empty;
        if (AdvantureConfig._levelStrategies != null && AdvantureConfig._levelStrategies.TryGetValue(level, out var strat) && strat != null)
        {
            desc = strat.GetMissionAwardDescription(result);
            if (string.IsNullOrEmpty(desc)) desc = strat.GetMissionDescription(result);
        }
        textMesh.text = string.IsNullOrEmpty(desc)
            ? $"{title} [{result}] {(active ? "√" : "")}"
            : $"{title}：{desc} {(active ? "（已启用）" : "（未启用）")}";
    }
}
