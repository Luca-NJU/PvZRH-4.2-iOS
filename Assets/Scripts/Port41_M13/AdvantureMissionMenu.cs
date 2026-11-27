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

public class AdvantureMissionMenu : BaseMenu
{
    public TextMeshProUGUI sampleText;
    public RectTransform contant;

    public AdvantureMissionMenu()
    {
    }
    protected override void Awake()
    {
        base.Awake();
        InitText();
    }
    private void InitText()
    {
        if (sampleText == null || contant == null) return;
        sampleText.gameObject.SetActive(false);
        for (int i = contant.childCount - 1; i >= 0; i--)
        {
            var ch = contant.GetChild(i);
            if (ch != null && ch != sampleText.transform)
                Destroy(ch.gameObject);
        }

        var data = AdvantureConfig.data;
        var list = (data?.missionDatas ?? new List<MissionData>())
            .Where(m => m != null)
            .OrderBy(m => (int)m.level)
            .ToList();

        float totalH = 0f;
        if (list.Count == 0)
        {
            var empty = Instantiate(sampleText, contant, false);
            empty.gameObject.SetActive(true);
            empty.text = "暂无已完成的任务奖励记录";
            totalH = 48f;
        }
        else
        {
            foreach (var m in list)
            {
                var row = Instantiate(sampleText, contant, false);
                row.gameObject.SetActive(true);
                string desc = string.Empty;
                if (AdvantureConfig._levelStrategies != null && AdvantureConfig._levelStrategies.TryGetValue(m.level, out var strat) && strat != null)
                    desc = strat.GetMissionAwardDescription(m.result);
                row.text = string.IsNullOrEmpty(desc) ? $"{m.level} - {m.result}" : $"{m.level} - {desc}";
                var btn = row.GetComponentInChildren<AdvantureAwardButton>(true);
                if (btn != null)
                {
                    btn.level = m.level;
                    btn.result = m.result;
                    btn.UpdateText();
                }
                totalH += 48f;
            }
        }
        contant.sizeDelta = new Vector2(contant.sizeDelta.x, Mathf.Max(contant.sizeDelta.y, totalH + 20f));
    }
    public void SwitchAward(AdvantureAwardButton award)
    {
        if (award == null || AdvantureConfig.data == null)
        {
            GameAPP.PlaySound(1);
            return;
        }
        var m = AdvantureConfig.data.missionDatas?.FirstOrDefault(x => x != null && x.level == award.level);
        if (m != null && m.unlockedResult != null && m.unlockedResult.Count > 1)
        {
            int idx = m.unlockedResult.IndexOf(award.result);
            var next = m.unlockedResult[(idx + 1) % m.unlockedResult.Count];
            award.result = next;
            AdvantureConfig.data.MissonComplete(award.level, next);
        }
        else
        {
            AdvantureConfig.data.MissonComplete(award.level, award.result);
        }
        award.UpdateText();
        SaveInfo.Instance?.SavePlayerData();
        InGameText.Instance?.ShowText($"已切换任务奖励：{award.level}", 2f, -400f);
        GameAPP.PlaySound(1);
    }
}
