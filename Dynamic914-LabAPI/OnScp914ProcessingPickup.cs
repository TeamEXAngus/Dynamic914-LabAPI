using Dynamic914.Dependency;
using InventorySystem.Items.Usables.Scp330;
using LabApi.Events.Arguments.Scp914Events;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;
using Scp914;
using Scp330Pickup = LabApi.Features.Wrappers.Scp330Pickup;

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

            if (Dynamic914.Instance.Config.AutoUnbagCandies && ev.Pickup is Scp330Pickup candyBag)
            {
                if (candyBag.ExposedCandy == CandyKindID.None)
                {
                    if (Dynamic914.Instance!.Config.ShowDebugMessages)
                    {
                        Logger.Debug($"Unbagging candies!");
                    }

                    UnbagCandies(candyBag, ev.KnobSetting);
                    ev.IsAllowed = false;
                    ev.Pickup.Destroy();
                    return;
                }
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

        private void UnbagCandies(Scp330Pickup candyBag, Scp914KnobSetting knobSetting)
        {
            foreach (var kind in candyBag.Candies)
            {
                var newBag = (Pickup.Create(ItemType.SCP330, candyBag.Position) as Scp330Pickup)!;
                newBag.Candies.Add(kind);
                newBag.ExposedCandy = kind;
                newBag.Spawn();

                Scp914.Scp914Upgrader.ProcessPickup(newBag.Base, true, knobSetting);
            }
        }
    }
}
