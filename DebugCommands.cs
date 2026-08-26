using System.Linq;
using Comfort.Common;
using EFT;
using EFT.Console.Core;
using EFT.HealthSystem;

namespace ContinuousHealing;

public abstract class DebugCommands
{
    [ConsoleCommand("damageLimbs")]
    public static void DamageLimbs()
    {
        if (Singleton<GameWorld>.Instantiated)
        {
            var gameWorld = Singleton<GameWorld>.Instance;
            if (gameWorld.MainPlayer != null)
            {
                gameWorld.MainPlayer.ActiveHealthController.ApplyDamage(EBodyPart.LeftArm, 20, default);
                gameWorld.MainPlayer.ActiveHealthController.ApplyDamage(EBodyPart.RightArm, 20, default);
            }
        }
    }

    [ConsoleCommand("restoreLimbs")]
    public static void RestoreLimbs()
    {
        if (Singleton<GameWorld>.Instantiated)
        {
            var gameWorld = Singleton<GameWorld>.Instance;
            if (gameWorld.MainPlayer != null)
            {
                gameWorld.MainPlayer.ActiveHealthController.RestoreFullHealth();
            }
        }
    }

    [ConsoleCommand("doBleed")]
    public static void DoBleed()
    {
        if (Singleton<GameWorld>.Instantiated)
        {
            var gameWorld = Singleton<GameWorld>.Instance;
            if (gameWorld.MainPlayer != null)
            {
                var healthController = gameWorld.MainPlayer.ActiveHealthController;
                foreach (var bodyPart in healthController.BodyState.Keys)
                {
                    var hasBleedingEffect = healthController.Effects.Any(effect =>
                        effect.FromBodyPart(bodyPart) &&
                        effect.Existing &&
                        effect is ActiveHealthController.Bleeding);

                    if (hasBleedingEffect)
                    {
                        continue;
                    }

                    gameWorld.MainPlayer.ActiveHealthController.DoBleed(false, bodyPart);
                    break;
                }
            }
        }
    }
}
