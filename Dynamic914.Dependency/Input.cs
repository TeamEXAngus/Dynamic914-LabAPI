using LabApi.Features.Console;
using LabApi.Features.Wrappers;
using Newtonsoft.Json.Linq;
using Scp914;

namespace Dynamic914.Dependency
{
    public abstract class Input
    {
        private string? _type;

        private readonly Output _rough;
        private readonly Output _coarse;
        private readonly Output _oneToOne;
        private readonly Output _fine;
        private readonly Output _veryFine;

        public Output Rough { get => _rough; }
        public Output Coarse { get => _coarse; }
        public Output OneToOne { get => _oneToOne; }
        public Output Fine { get => _fine; }
        public Output VeryFine { get => _veryFine; }

        private static Dictionary<string, Func<JToken, Output, Output, Output, Output, Output, Input?>> _factories = new();

        protected Input(Output rough, Output coarse, Output oneToOne, Output fine, Output veryFine)
        {
            _rough = rough;
            _coarse = coarse;
            _oneToOne = oneToOne;
            _fine = fine;
            _veryFine = veryFine;
        }

        public abstract bool RecipeIsFor(Item item);

        public abstract bool RecipeIsFor(Pickup pickup);

        public abstract int Priority { get; }

        public Output ForSetting(Scp914KnobSetting setting)
        {
            return setting switch
            {
                Scp914KnobSetting.Rough => Rough,
                Scp914KnobSetting.Coarse => Coarse,
                Scp914KnobSetting.OneToOne => OneToOne,
                Scp914KnobSetting.Fine => Fine,
                Scp914KnobSetting.VeryFine => VeryFine,
                _ => throw new ArgumentOutOfRangeException($"Invalid value {setting} for {nameof(Scp914KnobSetting)}")
            };
        }

        public static void RegisterInput(string type, Func<JToken, Output, Output, Output, Output, Output, Input?> factory)
        {
            if (_factories.ContainsKey(type))
            {
                Logger.Error($"An Input with type \"{type}\" already exists!");
                return;
            }

            _factories.Add(type, factory);
        }

        public static Input? Create(string type, JToken json, Output rough, Output coarse, Output oneToOne, Output fine, Output veryFine)
        {
            if (!_factories.ContainsKey(type))
            {
                Logger.Error($"Couldn't create Input of type \"{type}\" because no Input of that type has been registered!");
                return null;
            }

            var result = _factories[type](json, rough, coarse, oneToOne, fine, veryFine);

            if(result is null)
            {
                Logger.Error($"Couldn't create Input of type \"{type}\" because the factory method returned null!");
                return null;
            }

            result._type = type;
            return result;
        }

        protected virtual string DebugStringRecipeIsFor() => "no description set";

        public override string ToString()
        {
            return $"{nameof(Input)} of type {_type} for {DebugStringRecipeIsFor()}";
        }
    }
}