using System;
using BTD_Mod_Helper.Api.Enums;
using HarmonyLib;
using Il2CppAssets.Scripts.Simulation.Bloons;
using Il2CppAssets.Scripts.Simulation.Towers.Projectiles.Behaviors;

namespace TacticalTweaks.Tweaks;

public class BetterBloonMasterAlchemist : ToggleableTweak
{
    protected override bool DefaultEnabled => false;

    public override string Description =>
        "Makes Bloon Master Alchemists award the remaining pop cash when transmuting Bloons into Red Bloons.";

    protected override string Icon => VanillaSprites.BloonMasterAlchemistUpgradeIcon;

    private static BloonCash? pendingCash;

    internal sealed record BloonCash(Bloon Bloon, float Cash, int NonRegrowLayers);

    [HarmonyPatch(typeof(MorphBloon), nameof(MorphBloon.Collide))]
    internal static class MorphBloon_Collide
    {
        [HarmonyPrefix]
        internal static void Prefix(MorphBloon __instance, Bloon bloon, out BloonCash? __state)
        {
            __state = pendingCash;
            pendingCash = null;

            if (!GetInstance<BetterBloonMasterAlchemist>().Enabled) return;

            var stepper = __instance.Sim.bloonManager.bloonDegradeStepper;
            var cash = stepper.GetCashForLayers(bloon.bloonModel, int.MaxValue, bloon.lowestLayerNumber);
            var newBloon = __instance.Sim.model.GetBloon(__instance.morphBloonModel.bloonId);
            cash -= stepper.GetCashForLayers(newBloon, int.MaxValue, bloon.lowestLayerNumber);
            var layers = stepper.GetNonRegrowLayers(bloon.bloonModel, bloon.lowestLayerNumber) -
                         stepper.GetNonRegrowLayers(newBloon, bloon.lowestLayerNumber);
            pendingCash = new BloonCash(bloon, Math.Max(0, cash), Math.Max(0, layers));
        }

        [HarmonyFinalizer]
        internal static void Finalizer(BloonCash? __state)
        {
            pendingCash = __state;
        }
    }

    [HarmonyPatch(typeof(BloonDegradeStepper), nameof(BloonDegradeStepper.UpdateDamageResult))]
    internal static class BloonDegradeStepper_UpdateDamageResult
    {
        [HarmonyPostfix]
        internal static void Postfix(Bloon bloon)
        {
            if (pendingCash is not { } bloonCash || bloon.Pointer != bloonCash.Bloon.Pointer ||
                bloon.damageResult.numOfDegrades <= 0) return;

            bloon.damageResult.cash = bloonCash.Cash;
            bloon.damageResult.nonRegrowLayers = bloonCash.NonRegrowLayers;
        }
    }
}
