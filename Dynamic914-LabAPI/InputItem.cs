using Dynamic914.Dependency;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;
using Newtonsoft.Json.Linq;

namespace Dynamic914
{
    internal class InputItem : Input
    {
        private readonly ItemType _type;

        private InputItem(ItemType type, Output rough, Output coarse, Output oneToOne, Output fine, Output veryFine)
            : base(rough, coarse, oneToOne, fine, veryFine)
        {
            _type = type;
        }

        public override int Priority => -1;

        public override bool RecipeIsFor(Item item)
        {
            return item.Type == _type;
        }

        public override bool RecipeIsFor(Pickup pickup)
        {
            return pickup.Type == _type;
        }

        public static Input? Create(JToken value, Output rough, Output coarse, Output oneToOne, Output fine, Output veryFine)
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

            return new InputItem(type, rough, coarse, oneToOne, fine, veryFine);
        }

        protected override string DebugStringRecipeIsFor()
        {
            return _type.ToString();
        }
    }
}