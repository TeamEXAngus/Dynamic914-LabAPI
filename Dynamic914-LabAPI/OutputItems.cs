using Dynamic914.Dependency;
using InventorySystem;
using LabApi.Features.Wrappers;
using MEC;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Logger = LabApi.Features.Console.Logger;

namespace Dynamic914
{
    internal class OutputItems : OutputEntry
    {
        private readonly ItemType[] _items;

        private OutputItems(ItemType[] items)
        {
            _items = items;
        }

        public override void GiveTo(Player player)
        {
            foreach (var item in _items)
            {
                if (player.Inventory.UserInventory.Items.Count >= Inventory.MaxSlots)
                {
                    Timing.CallDelayed(0.1f, () =>
                    {
                        Pickup.Create(item, player.Position)!.Spawn();
                    });
                    continue;
                }

                player.Inventory.ServerAddItem(item, InventorySystem.Items.ItemAddReason.Scp914Upgrade);
            }
        }

        public override void Spawn(Vector3 position)
        {
            foreach (var item in _items)
            {
                Pickup.Create(item, position)!.Spawn();
            }
        }

        public static OutputEntry? Create(JToken value)
        {
            if (value.Type != JTokenType.Array)
            {
                Logger.Error($"Property \"value\" must be an array!");
                return null;
            }

            var valueArray = value as JArray;

            var itemCount = valueArray!.Count;

            if (itemCount == 0)
            {
                Logger.Error("Property \"value\" must contain at least one item!");
                return null;
            }

            ItemType[] items = new ItemType[itemCount];

            for (int i = 0; i < itemCount; i++)
            {
                if (valueArray[i].Type != JTokenType.String)
                {
                    Logger.Error($"Property \"value\" must be an array of strings!");
                    return null;
                }

                var strValue = (valueArray[i] as JValue)!.Value as string;

                if (!Enum.TryParse(strValue, out ItemType type))
                {
                    Logger.Error($"Couldn't convert {strValue} to an ItemType!");
                    return null;
                }

                items[i] = type;
            }

            return new OutputItems(items);
        }
    }
}