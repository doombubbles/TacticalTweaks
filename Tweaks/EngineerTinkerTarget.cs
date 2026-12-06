using System.Collections.Generic;
using System.Linq;
using BTD_Mod_Helper.Api.Enums;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.TowerFilters;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppNinjaKiwi.Localization;
using TextTable = Il2CppSystem.Collections.Generic.Dictionary<string, string>;

namespace TacticalTweaks.Tweaks;
public class EngineerTinkerTarget : ToggleableTweak
{
    private const string Level4DescriptionKey = "Rosalia Level 4 Description";
    private const string SubText = "Monkey Sub";
    private const string EngineerText = "Engineer Monkey";

    private static string? vanillaLevel4Description;

    protected override bool DefaultEnabled => false;

    public override string Description =>
        "Makes the Engineer Monkey one of Rosalia's Tinker Targets, replacing the Monkey Sub.";

    protected override string Icon => VanillaSprites.BuffIconRosalia;

    public override void OnNewGameModel(GameModel gameModel)
    {
        UpdateDescriptions();

        if (!Enabled) return;

        foreach (var rosalia in gameModel.GetTowersWithBaseId(TowerType.Rosalia).AsIEnumerable())
        {
            rosalia.GetDescendants<Model>().ForEach(model =>
            {
                if (model.Is(out SupportModel supportModel))
                {
                    UpdateFilters(supportModel.filters);
                }

                if (model.Is(out FilterInBaseTowerIdModel filter))
                {
                    UpdateFilter(filter);
                }

                if (model.Is(out DiscountZoneModel discountZone))
                {
                    UpdateFilters(discountZone.filters);
                    if (UpdateIds(discountZone.towerBaseIdList) is { } ids)
                    {
                        discountZone.towerBaseIdList = ids;
                        discountZone.towerBaseIds = string.Join(",", ids);
                    }
                }

                if (model.Is(out BuffTowerSellValueInRadiusModel sellValueBuff))
                {
                    UpdateFilters(sellValueBuff.filters);
                    if (UpdateIds(sellValueBuff.towerIdsArray) is { } ids)
                    {
                        sellValueBuff.towerIdsArray = ids;
                        sellValueBuff.towerIds = string.Join(",", ids);
                    }
                }
            });
        }
    }

    public override void OnSaveSettings() => UpdateDescriptions();

    public override void RegisterText(TextTable textTable)
    {
        base.RegisterText(textTable);
        UpdateDescription(textTable);
    }

    private void UpdateFilters(Il2CppReferenceArray<TowerFilterModel>? filters)
    {
        if (filters == null) return;

        foreach (var towerFilterModel in filters)
        {
            if (towerFilterModel != null && towerFilterModel.Is(out FilterInBaseTowerIdModel filter))
            {
                UpdateFilter(filter);
            }
        }
    }

    private void UpdateFilter(FilterInBaseTowerIdModel filter)
    {
        if (UpdateIds(filter.baseIds) is { } ids)
        {
            filter.baseIds = ids;
        }
    }
    private string[]? UpdateIds(IEnumerable<string>? towerIds)
    {
        if (towerIds == null) return null;

        var ids = towerIds.ToList();
        if (!ids.Contains(TowerType.MonkeySub)) return null;

        return ids
            .Select(id => id == TowerType.MonkeySub ? TowerType.EngineerMonkey : id)
            .Distinct()
            .ToArray();
    }

    private void UpdateDescriptions()
    {
        var localizationManager = LocalizationManager.Instance;
        if (localizationManager == null) return;

        UpdateDescription(localizationManager.defaultTable);
        UpdateDescription(localizationManager.textTable);
    }
    private void UpdateDescription(TextTable? textTable)
    {
        if (textTable == null || !textTable.TryGetValue(Level4DescriptionKey, out var current)) return;

        vanillaLevel4Description ??= current;
        var vanilla = vanillaLevel4Description;
        if (!vanilla.Contains(SubText)) return;

        var replaced = vanilla.Replace(SubText, EngineerText);

        if (current != vanilla && current != replaced) return;

        textTable[Level4DescriptionKey] = Enabled ? replaced : vanilla;
    }
}
