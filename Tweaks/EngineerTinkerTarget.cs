using System.Collections.Generic;
using System.Linq;
using BTD_Mod_Helper.Api.Data;
using BTD_Mod_Helper.Api.Enums;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.TowerFilters;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace TacticalTweaks.Tweaks;
public class EngineerTinkerTarget : ToggleableTweak
{
    protected override bool DefaultEnabled => false;

    public override string Description =>
        "Makes the Engineer Monkey one of Rosalia's Tinker Targets, replacing the Monkey Sub.";

    protected override string Icon => VanillaSprites.BuffIconRosalia;

    public override void OnNewGameModel(GameModel gameModel)
    {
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

    private class Level4Description : ModTextOverride
    {
        public override string LocalizationKey => "Rosalia Level 4 Description";

        public override bool Active => GetInstance<EngineerTinkerTarget>().Enabled;

        public override string TextValue => OriginalText.Replace("Monkey Sub", "Engineer Monkey");
    }
}

