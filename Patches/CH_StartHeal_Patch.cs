using System.Reflection;
using EFT;
using SPTushonka.Reflection.Patching;

namespace ContinuousHealing.Patches;

internal sealed class CH_StartHeal_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(Player.MedsController)
            .GetMethod(nameof(Player.MedsController.Spawn));
    }

    [PatchPrefix]
    public static void Prefix(Player.MedsController __instance)
    {
        if (__instance._player.IsYourPlayer)
        {
            CH_EndHeal_Patch.CancelRequested = false;
            CH_EndHeal_Patch.Animation = 0;
        }
    }
}
