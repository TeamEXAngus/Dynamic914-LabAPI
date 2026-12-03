using Dynamic914.Dependency;
using InventorySystem;
using LabApi.Features.Wrappers;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Logger = LabApi.Features.Console.Logger;

namespace Dynamic914
{
    internal class OutputItem : OutputEntry
    {
        private readonly ItemType _type;

        private OutputItem(ItemType type)
        {
            _type = type;
        }

        public override void GiveTo(Player player)
        {
            if (_type == ItemType.None)
            {
                return;
            }

            player.Inventory.ServerAddItem(_type, InventorySystem.Items.ItemAddReason.Scp914Upgrade);
        }

        public override void Spawn(Vector3 position)
        {
            if (_type == ItemType.None)
            {
                return;
            }

            var pickup = Pickup.Create(_type, position);

            if (pickup is null)
            {
                Logger.Error("Tried to spawn pickup but pickup was null!");
                return;
            }

            pickup.Spawn();
        }

        public static OutputEntry? Create(JToken value)
        {
            if (value.Type != JTokenType.String)
            {
                Logger.Error($"Property \"value\" must be a string!");
                return null;
            }

            var strValue = (value as JValue)!.Value as string;

            if (!Enum.TryParse(strValue, out ItemType type))
            {
                Logger.Error($"Couldn't convert {strValue} to an ItemType!");
                return null;
            }

            return new OutputItem(type);
        }
    }
}