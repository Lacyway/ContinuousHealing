using System.Reflection;
using EFT.HealthSystem;
using SPTushonka.Reflection.Patching;

namespace ContinuousHealing.Patches;

internal sealed class CH_CancelHeal_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(PlayerHealthController)
            .GetMethod(nameof(PlayerHealthController.CancelApplyingItem));
    }

    [PatchPrefix]
    public static void Prefix(PlayerHealthController __instance)
    {
#if DEBUG
        CH_Plugin.CH_Logger.LogWarning("Cancel requested!");
#endif
        if (__instance.Player.IsYourPlayer)
        {
            CH_EndHeal_Patch.CancelRequested = true;
        }
    }
}
