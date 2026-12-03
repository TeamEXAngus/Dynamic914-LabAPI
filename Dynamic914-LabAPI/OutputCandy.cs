using Dynamic914.Dependency;
using InventorySystem.Items.Usables.Scp330;
using LabApi.Features.Wrappers;
using MEC;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Logger = LabApi.Features.Console.Logger;
using Scp330Pickup = LabApi.Features.Wrappers.Scp330Pickup;

namespace Dynamic914
{
    internal class OutputCandy : OutputEntry
    {
        private readonly CandyKindID _kind;

        private OutputCandy(CandyKindID kind)
        {
            _kind = kind;
        }

        public override void GiveTo(Player player)
        {
            if(Scp330Bag.TryAddCandy(player.ReferenceHub, _kind))
            {
                return;
            }

            Timing.CallDelayed(0.1f, () =>
            {
                var newBag = (Pickup.Create(ItemType.SCP330, player.Position) as Scp330Pickup)!;
                newBag.Candies.Add(_kind);
                newBag.ExposedCandy = _kind;
                newBag.Spawn();
            });
        }

        public override void Spawn(Vector3 position)
        {
            var newBag = (Pickup.Create(ItemType.SCP330, position) as Scp330Pickup)!;
            newBag.Candies.Add(_kind);
            newBag.ExposedCandy = _kind;
            newBag.Spawn();
        }

        public static OutputEntry? Create(JToken value)
        {
            if (value.Type != JTokenType.String)
            {
                Logger.Error($"Property \"value\" must be a string!");
                return null;
            }

            var strValue = (value as JValue)!.Value as string;

            if (!Enum.TryParse(strValue, out CandyKindID kind))
            {
                Logger.Error($"Couldn't convert {strValue} to an ItemType!");
                return null;
            }

            return new OutputCandy(kind);
        }
    }
}
