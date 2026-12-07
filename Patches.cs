using CustomPlayerEffects;
using HarmonyLib;
using JetBrains.Annotations;

namespace BetterColas;

[HarmonyPatch(typeof(AntiScp207), nameof(AntiScp207.CurrentHealing), MethodType.Getter)]
[UsedImplicitly]
public static class CurrentAntiScp207HealingPatch
{
    // ReSharper disable once InconsistentNaming
    [UsedImplicitly]
    private static void Postfix(ref float __result)
    {
        var instance = MainPlugin.Instance;
        if (!instance.PatchesEnabled)
            return;

        var multiplier = instance.Config.Anti207HealMultiplier;

        __result *= multiplier;
    }
}
