using Dynamic914.Dependency;
using LabApi.Features.Console;
using LabApi.Loader.Features.Paths;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Dynamic914
{
    public class JSONConfig
    {
        internal List<Input>? Recipes;

        private const string CONFIG_NAME = "config.json";

        public void LoadRecipes()
        {
            List<Input> unorderedRecipes = new();

            var configPath = Path.Combine(PathManager.Configs.FullName, ServerStatic.ServerPort.ToString(), Dynamic914.Instance!.Name, CONFIG_NAME);

            if (!File.Exists(configPath))
            {
                Logger.Warn("No config found. Generating config...");
                Logger.Warn("Please restart the server after making any changes");
                File.WriteAllText(configPath, DefaultConfig.DEFAULT_CONFIG);
                return;
            }

            var contents = File.ReadAllText(configPath);
            JObject root;

            try
            {
                root = JObject.Parse(contents);
            }
            catch (JsonReaderException jre)
            {
                Logger.Error($"Error parsing JSON: {jre.Message}");
                return;
            }

            if (!root.TryGetValue("recipes", out var allRecipes))
            {
                Logger.Error("Config must contain a top-level JSON object with property \"recipes\"");
                Logger.Error("Example:");
                Logger.Error("\t{");
                Logger.Error("\t\t\"recipes\" : []");
                Logger.Error("\t}");
                return;
            }

            if (allRecipes.Type != JTokenType.Array)
            {
                Logger.Error("Config \"recipes\" must be an array!");
                Logger.Error("Example:");
                Logger.Error("\t{");
                Logger.Error("\t\t\"recipes\"");
                Logger.Error("\t\t[");
                Logger.Error("\t\t\t{}");
                Logger.Error("\t\t]");
                Logger.Error("\t}");
            }

            var recipeCount = allRecipes.Count();

            if (recipeCount == 0)
            {
                Logger.Warn("Recipes is empty");
                return;
            }

            for (int i = 0; i < recipeCount; i++)
            {
                if (allRecipes[i] is not JObject recipeObj)
                {
                    Logger.Error($"Recipe number {i + 1} is invalid! Must be an object!");
                    continue;
                }

                if (!recipeObj.TryGetValue("type", out var type))
                {
                    Logger.Error($"Recipe number {i + 1} is invalid! Does not contain a \"type\" property!");
                    continue;
                }

                if (type.Type != JTokenType.String)
                {
                    Logger.Error($"Recipe number {i + 1} is invalid! \"type\" property must be a string!");
                    continue;
                }

                if (!recipeObj.TryGetValue("value", out var value))
                {
                    Logger.Error($"Recipe number {i + 1} is invalid! Does not contain a \"value\" property!");
                    continue;
                }

                if (!recipeObj.TryGetValue("rough", out var rough))
                {
                    Logger.Error($"Recipe number {i + 1} is invalid! Does not contain a \"rough\" property!");
                    continue;
                }

                if (rough is not JArray roughArray)
                {
                    Logger.Error($"Recipe number {i + 1} is invalid! \"rough\" property must be an array!");
                    continue;
                }

                if (!recipeObj.TryGetValue("coarse", out var coarse))
                {
                    Logger.Error($"Recipe number {i + 1} is invalid! Does not contain a \"coarse\" property!");
                    continue;
                }

                if (coarse is not JArray coarseArray)
                {
                    Logger.Error($"Recipe number {i + 1} is invalid! \"coarse\" property must be an array!");
                    continue;
                }

                if (!recipeObj.TryGetValue("oneone", out var oneToOne))
                {
                    Logger.Error($"Recipe number {i + 1} is invalid! Does not contain a \"oneone\" property!");
                    continue;
                }

                if (oneToOne is not JArray oneToOneArray)
                {
                    Logger.Error($"Recipe number {i + 1} is invalid! \"oneone\" property must be an array!");
                    continue;
                }

                if (!recipeObj.TryGetValue("fine", out var fine))
                {
                    Logger.Error($"Recipe number {i + 1} is invalid! Does not contain a \"fine\" property!");
                    continue;
                }

                if (fine is not JArray fineArray)
                {
                    Logger.Error($"Recipe number {i + 1} is invalid! \"fine\" property must be an array!");
                    continue;
                }

                if (!recipeObj.TryGetValue("veryfine", out var veryFine))
                {
                    Logger.Error($"Recipe number {i + 1} is invalid! Does not contain a \"veryfine\" property!");
                    continue;
                }

                if (veryFine is not JArray veryFineArray)
                {
                    Logger.Error($"Recipe number {i + 1} is invalid! \"veryfine\" property must be an array!");
                    continue;
                }

                var roughOutput = Output.Create(roughArray);
                var coarseOutput = Output.Create(coarseArray);
                var oneToOneOutput = Output.Create(oneToOneArray);
                var fineOutput = Output.Create(fineArray);
                var veryFineOutput = Output.Create(veryFineArray);

                if (roughOutput is null || coarseOutput is null || oneToOneOutput is null || fineOutput is null || veryFineOutput is null)
                {
                    Logger.Error($"Recipe number {i + 1} is invalid! One or more outputs are invalid!");
                    continue;
                }

                var input = Input.Create(((type as JValue)!.Value as string)!, value, roughOutput, coarseOutput, oneToOneOutput, fineOutput, veryFineOutput);

                if (input is null)
                {
                    Logger.Error($"Failed to create recipe number {i + 1}");
                    return;
                }

                unorderedRecipes.Add(input);
            }

            Recipes = unorderedRecipes.OrderByDescending(r => r.Priority).ToList();
        }
    }
}