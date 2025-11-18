using LabApi.Events.Handlers;
using LabApi.Features;
using LabApi.Loader.Features.Plugins;
using Dynamic914.Dependency;
using LabApi.Loader.Features.Plugins.Enums;
using InventorySystem;
using Scp914.Processors;
using LabApi.Features.Console;

namespace Dynamic914
{
    public class Dynamic914 : Plugin<Config>
    {
        public override string Name => "Dynamic 914";

        public override string Description => "Allows for custom recipes in SCP-914";

        public override string Author => "TeamEXAngus";

        public override Version Version => new Version(1, 0, 0);

        public override Version RequiredApiVersion => new Version(LabApiProperties.CompiledVersion);

        public override LoadPriority Priority => LoadPriority.Low;

        public static Dynamic914 Instance;

        public JSONConfig JSONConfig;

        private Handlers.Handlers Handlers;

        public override void Disable()
        {
            Scp914Events.ProcessingInventoryItem -= Handlers.ProcessingInventoryItem;
            Scp914Events.ProcessingPickup -= Handlers.ProcessingPickup;

            Instance = null;
        }

        public override void Enable()
        {
            Instance = this;

            Input.RegisterInput("item", InputItem.Create);

            Output.RegisterOutput("item", OutputItem.Create);
            Output.RegisterOutput("items", OutputItems.Create);
            Output.RegisterOutput("ammo", OutputAmmo.Create);

            JSONConfig = new();
            JSONConfig.LoadRecipes();

            Handlers = new();

            Scp914Events.ProcessingInventoryItem += Handlers.ProcessingInventoryItem;
            Scp914Events.ProcessingPickup += Handlers.ProcessingPickup;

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

                Logger.Debug($"Creating Scp914ItemProcessor for {kvp.Key}");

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