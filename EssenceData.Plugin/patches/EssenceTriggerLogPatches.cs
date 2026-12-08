using Conductor.Extensions;
using HarmonyLib;

namespace EssenceData.patches
{
    // Debug logging for essence trigger upgrades (Slay, Strike, ...), on only when the [Logging] Debug
    // config entry is true. Everything goes through the BepInEx logger, so it lands in LogOutput.log
    // next to the other mod logs. Three points:
    //  - a trigger from an essence upgrade is added to a unit: which trigger, which effects;
    //  - FireTriggers runs on a fused unit: which trigger, how many trigger states match;
    //  - the game's TestEffects pre-check on an essence trigger's effects: pass or fail. A failed
    //    check skips the trigger silently, with no notification, which is what a trigger that
    //    "does nothing" usually is.
    static class EssenceTriggerLog
    {
        // Effect data of every essence trigger seen on a spawned unit, to recognise them in TestEffects.
        internal static readonly HashSet<CardEffectData> EssenceEffects = [];

        internal static bool IsFused(CharacterState unit) =>
            unit.GetSpawnerCard()?.GetCardStateModifiers().GetCardUpgrades().Any(u => u.IsEssenceUpgrade()) == true;

        internal static CardUpgradeState? EssenceUpgradeOf(CharacterState unit, CharacterTriggerData trigger) =>
            unit.GetSpawnerCard()?.GetCardStateModifiers().GetCardUpgrades()
                .FirstOrDefault(u => u.IsEssenceUpgrade() && u.GetTriggerUpgrades().Contains(trigger));

        internal static string Describe(CardEffectData effect)
        {
            var statuses = effect.GetParamStatusEffectStackData() is { Length: > 0 } s
                ? " statuses=[" + string.Join(", ", s.Select(x => $"{x.statusId}x{x.count}")) + "]"
                : "";
            return $"{effect.GetEffectStateName()}(target={effect.GetTargetMode()}/{effect.GetTargetTeamType()}, int={effect.GetParamInt()}, bool2={effect.GetParamBool2()}{statuses})";
        }
    }

    [HarmonyPatch(typeof(CharacterState), "AddNewCharacterTriggerState")]
    static class CharacterState_AddNewCharacterTriggerState_LogEssenceTrigger
    {
        static void Postfix(CharacterState __instance, CharacterTriggerData triggerData, string id)
        {
            if (!Plugin.DebugLogging) return;
            var upgrade = EssenceTriggerLog.EssenceUpgradeOf(__instance, triggerData);
            if (upgrade == null) return;
            var effects = triggerData.GetEffects();
            foreach (var e in effects) EssenceTriggerLog.EssenceEffects.Add(e);
            Plugin.LogDebug($"[essence] {__instance.GetName()} gets {triggerData.GetTrigger()} from {upgrade.GetAssetName()} (id='{id}'): "
                + (effects.Count == 0 ? "NO EFFECTS" : string.Join("; ", effects.Select(EssenceTriggerLog.Describe))));
        }
    }

    [HarmonyPatch(typeof(CharacterState), nameof(CharacterState.FireTriggers))]
    static class CharacterState_FireTriggers_LogFusedUnit
    {
        static void Prefix(CharacterState __instance, CharacterTriggerData.Trigger trigger)
        {
            if (!Plugin.DebugLogging || __instance.PreviewMode || !EssenceTriggerLog.IsFused(__instance)) return;
            var matching = __instance.GetTriggers().Where(t => t.GetTrigger() == trigger).ToList();
            var fromEssence = matching.Count(t => EssenceTriggerLog.EssenceUpgradeOf(__instance, t.GetTriggerData()) != null);
            Plugin.LogDebug($"[essence] FireTriggers {trigger} on {__instance.GetName()}: {matching.Count} trigger state(s), {fromEssence} from essence");
        }
    }

    [HarmonyPatch(typeof(CombatManager), nameof(CombatManager.TestEffects))]
    static class CombatManager_TestEffects_LogEssenceEffects
    {
        static void Postfix(List<CardEffectState> effects, CharacterState selfTarget, bool __result, CommonSelectionBehavior.SelectionError lastFailedEffectError)
        {
            if (!Plugin.DebugLogging || effects == null || !effects.Any(e => EssenceTriggerLog.EssenceEffects.Contains(e.GetSourceCardEffectData()))) return;
            Plugin.LogDebug($"[essence] TestEffects for {selfTarget?.GetName() ?? "?"}: {(__result ? "pass" : $"FAIL ({lastFailedEffectError})")} - "
                + string.Join("; ", effects.Select(e => EssenceTriggerLog.Describe(e.GetSourceCardEffectData()))));
        }
    }
}
