using Dynamic914.Dependency;
using LabApi.Events.Arguments.Scp914Events;
using LabApi.Features.Console;

namespace Dynamic914.Handlers
{
    internal partial class Handlers
    {
        public void ProcessingInventoryItem(Scp914ProcessingInventoryItemEventArgs ev)
        {
            if (Dynamic914.Instance.Config.ShowDebugMessages)
            {
                Logger.Debug($"914 processing intentory item of type {ev.Item.Type}");
            }

            if (!BestRecipe(ev.Item, out Input recipe))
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

            Output output = recipe.ForSetting(ev.KnobSetting);

            ev.Player.RemoveItem(ev.Item);

            output.GiveTo(ev.Player);
        }
    }
}