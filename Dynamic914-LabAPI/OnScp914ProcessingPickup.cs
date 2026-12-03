using Dynamic914.Dependency;
using LabApi.Events.Arguments.Scp914Events;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Console;

namespace Dynamic914
{
    internal partial class Handlers : CustomEventsHandler
    {
        public override void OnScp914ProcessingPickup(Scp914ProcessingPickupEventArgs ev)
        {
            if (Dynamic914.Instance!.Config.ShowDebugMessages)
            {
                Logger.Debug($"914 processing pickup of type {ev.Pickup.Type}");
            }

            if (!BestRecipe(ev.Pickup, out Input? recipe))
            {
                if (Dynamic914.Instance.Config.ShowDebugMessages)
                {
                    Logger.Debug($"No recipe found!");
                }

                return;
            }

            if (Dynamic914.Instance.Config.ShowDebugMessages)
            {
                Logger.Debug($"Found recipe!");
            }

            ev.IsAllowed = false;

            Output output = recipe!.ForSetting(ev.KnobSetting);

            ev.Pickup.Destroy();
            output.Spawn(ev.NewPosition);
        }
    }
}
