using System.Linq;
using Comfort.Common;
using EFT;
using EFT.Ballistics;
using EFT.HealthSystem;
using SPTushonka.Reflection.Commands;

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
                gameWorld.MainPlayer.ActiveHealthController.ApplyDamage(EBodyPart.LeftArm, 20, new DamageInfo());
                gameWorld.MainPlayer.ActiveHealthController.ApplyDamage(EBodyPart.RightArm, 20, new DamageInfo());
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
