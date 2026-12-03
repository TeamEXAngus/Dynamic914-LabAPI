using LabApi.Features;
using LabApi.Loader.Features.Plugins;
using Dynamic914.Dependency;
using LabApi.Loader.Features.Plugins.Enums;
using InventorySystem;
using Scp914.Processors;
using LabApi.Features.Console;
using LabApi.Events.CustomHandlers;

namespace Dynamic914
{
    public class Dynamic914 : Plugin<Config>
    {
        public override string Name { get; } = "Dynamic 914";

        public override string Description { get; } = "Allows for custom recipes in SCP-914";

        public override string Author { get; } = "TeamEXAngus";

        public override Version Version { get; } = new Version(1, 2, 0);

        public override Version RequiredApiVersion { get; } = new Version(LabApiProperties.CompiledVersion);

        public override LoadPriority Priority { get; } = LoadPriority.Low;

        public static Dynamic914? Instance;

        public JSONConfig? JSONConfig;

        private readonly Handlers EventHandlers = new();

        public override void Disable()
        {
            CustomHandlersManager.UnregisterEventsHandler(EventHandlers);
            Instance = null;
        }

        public override void Enable()
        {
            CustomHandlersManager.RegisterEventsHandler(EventHandlers);
            Instance = this;

            Input.RegisterInput("item", InputItem.Create);
            Input.RegisterInput("candy", InputCandy.Create);

            Output.RegisterOutput("item", OutputItem.Create);
            Output.RegisterOutput("items", OutputItems.Create);
            Output.RegisterOutput("ammo", OutputAmmo.Create);
            Output.RegisterOutput("candy", OutputCandy.Create);

            JSONConfig = new();
            JSONConfig.LoadRecipes();

            AddProcessorsForAllItemTypes();
        }

        private void AddProcessorsForAllItemTypes()
        {
            foreach (var kvp in InventoryItemLoader.AvailableItems)
            {
                if (kvp.Value.TryGetComponent<Scp914ItemProcessor>(out _))
                {
                    continue;
                }

                if (Config.ShowDebugMessages)
                {
                    Logger.Debug($"Creating Scp914ItemProcessor for {kvp.Key}");
                }

                var processor = kvp.Value.gameObject.AddComponent<StandardItemProcessor>();
                
                processor._roughOutputs = [kvp.Key];
                processor._coarseOutputs = [kvp.Key];
                processor._oneToOneOutputs = [kvp.Key];
                processor._fineOutputs = [kvp.Key];
                processor._veryFineOutputs = [kvp.Key];
                processor._fireUpgradeTrigger = true;
                
            }
        }
    }
}