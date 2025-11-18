using Dynamic914.Dependency;
using LabApi.Events.Arguments.Scp914Events;
using LabApi.Features.Console;

namespace Dynamic914.Handlers
{
    internal partial class Handlers
    {
        public void ProcessingPickup(Scp914ProcessingPickupEventArgs ev)
        {
            if (true)//Dynamic914.Instance.Config.ShowDebugMessages)
            {
                Logger.Debug($"914 processing pickup of type {ev.Pickup.Type}");
            }

            if (!BestRecipe(ev.Pickup, out Input recipe))
            {
                if (true)//Dynamic914.Instance.Config.ShowDebugMessages)
                {
                    Logger.Debug($"No recipe found!");
                }

                return;
            }

            if (true)//Dynamic914.Instance.Config.ShowDebugMessages)
            {
                Logger.Debug($"Found recipe!");
            }

            ev.IsAllowed = false;

            Output output = recipe.ForSetting(ev.KnobSetting);

            ev.Pickup.Destroy();
            output.Spawn(ev.NewPosition);
        }
    }
}