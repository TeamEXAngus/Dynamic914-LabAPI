using Dynamic914.Dependency;
using LabApi.Features.Wrappers;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Logger = LabApi.Features.Console.Logger;

namespace Dynamic914
{
    internal class OutputAmmo : OutputEntry
    {
        private readonly ItemType _ammoType;
        private readonly ushort _amount;

        private OutputAmmo(ItemType type, ushort amount)
        {
            _ammoType = type;
            _amount = amount;
        }

        public override void GiveTo(Player player)
        {
            player.AddAmmo(_ammoType, _amount);
        }

        public override void Spawn(Vector3 position)
        {
            var ammoPickup = Pickup.Create(_ammoType, position) as AmmoPickup;

            ammoPickup!.Ammo = _amount;

            ammoPickup.Spawn();
        }

        public static OutputEntry? Create(JToken value)
        {
            if (value is not JObject valueObj)
            {
                Logger.Error("Property \"value\" must be an object!");
                return null;
            }

            if (!valueObj.TryGetValue("type", out var typeToken))
            {
                Logger.Error("Property \"value\" does not contain a \"type\" property!");
                return null;
            }

            if (typeToken.Type != JTokenType.String)
            {
                Logger.Error("Property \"type\" must be a string!");
                return null;
            }

            var typeStr = (typeToken as JValue)!.Value as string;

            if (!Enum.TryParse(typeStr, out ItemType type))
            {
                Logger.Error($"Couldn't convert {typeStr} to an ItemType!");
                return null;
            }

            if (!IsAmmoType(type))
            {
                Logger.Error($"ItemType {type} is not a valid ammo type!");
            }

            if (!valueObj.TryGetValue("amount", out var amountToken))
            {
                Logger.Error("Property \"value\" does not contain an \"amount\" property!");
                return null;
            }

            if (amountToken.Type != JTokenType.Integer)
            {
                Logger.Error("Property \"type\" must be an integer!");
                return null;
            }

            var amount = (ushort)((amountToken as JValue)!.Value)!;

            return new OutputAmmo(type, amount);
        }

        private static bool IsAmmoType(ItemType type)
        {
            switch (type)
            {
                case ItemType.Ammo9x19:
                case ItemType.Ammo556x45:
                case ItemType.Ammo762x39:
                case ItemType.Ammo44cal:
                case ItemType.Ammo12gauge:
                    return true;

                default:
                    return false;
            }
        }
    }
}