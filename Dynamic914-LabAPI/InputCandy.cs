using Dynamic914.Dependency;
using InventorySystem.Items.Usables.Scp330;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;
using Newtonsoft.Json.Linq;
using Scp330Pickup = LabApi.Features.Wrappers.Scp330Pickup;

namespace Dynamic914
{
    internal class InputCandy : Input
    {
        private readonly CandyKindID _kind;

        private InputCandy(CandyKindID kind, Output rough, Output coarse, Output oneToOne, Output fine, Output veryFine)
            : base(rough, coarse, oneToOne, fine, veryFine)
        {
            _kind = kind;
        }

        public override int Priority => 1;

        public override bool RecipeIsFor(Item item)
        {
            return false; // Upgrading candies only supported through pickups.
        }

        public override bool RecipeIsFor(Pickup pickup)
        {
            if (pickup is not Scp330Pickup candyBag)
            {
                return false;
            }

            if (candyBag.Candies.Count != 1)
            {
                return false;
            }

            return candyBag.ExposedCandy == _kind;
        }

        public static Input? Create(JToken value, Output rough, Output coarse, Output oneToOne, Output fine, Output veryFine)
        {
            if (value.Type != JTokenType.String)
            {
                Logger.Error($"Property \"value\" must be a string!");
                return null;
            }

            var strValue = (value as JValue)!.Value as string;

            if (!Enum.TryParse(strValue, out CandyKindID kind))
            {
                Logger.Error($"Couldn't convert {strValue} to a CandyKindID!");
                return null;
            }

            return new InputCandy(kind, rough, coarse, oneToOne, fine, veryFine);
        }

        protected override string DebugStringRecipeIsFor()
        {
            return _kind.ToString();
        }
    }
}
