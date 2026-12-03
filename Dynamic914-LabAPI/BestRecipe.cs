using Dynamic914.Dependency;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;

namespace Dynamic914
{
    internal partial class Handlers : CustomEventsHandler
    {
        private bool BestRecipe(Item item, out Input? recipe)
        {
            foreach (Input input in Dynamic914.Instance!.JSONConfig!.Recipes!)
            {
                if (Dynamic914.Instance.Config.ShowDebugMessages)
                {
                    Logger.Debug($"Checking if recipe {input} applies to Pickup {item.Type}");
                }

                if (input.RecipeIsFor(item))
                {
                    recipe = input;
                    return true;
                }
            }

            recipe = null;
            return false;
        }

        private bool BestRecipe(Pickup pickup, out Input? recipe)
        {
            foreach (Input input in Dynamic914.Instance!.JSONConfig!.Recipes!)
            {
                if (Dynamic914.Instance.Config.ShowDebugMessages)
                {
                    Logger.Debug($"Checking if recipe {input} applies to Pickup {pickup.Type}");
                }

                if (input.RecipeIsFor(pickup))
                {
                    recipe = input;
                    return true;
                }
            }

            recipe = null;
            return false;
        }
    }
}