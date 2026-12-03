using LabApi.Features.Wrappers;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Logger = LabApi.Features.Console.Logger;

namespace Dynamic914.Dependency
{
    public sealed class Output
    {
        private readonly List<OutputEntry> _rolls;

        private static Dictionary<string, Func<JToken, OutputEntry?>> _factories = new();

        private OutputEntry ChooseRandom()
        {
            var index = RandomGenerator.GetUInt16() % _rolls.Count;
            return _rolls[index];
        }

        public void GiveTo(Player player)
        {
            ChooseRandom().GiveTo(player);
        }

        public void Spawn(Vector3 position)
        {
            ChooseRandom().Spawn(position);
        }

        public static Output? Create(JArray rolls)
        {
            var rollsList = new List<OutputEntry>();

            var count = rolls.Count;

            if (count == 0)
            {
                Logger.Error("Output cannot be empty!");
                return null;
            }

            for (int i = 0; i < count; i++)
            {
                if (rolls[i] is not JObject rollObj)
                {
                    Logger.Error("Output element must be object!");
                    return null;
                }

                if (!rollObj.TryGetValue("type", out var type))
                {
                    Logger.Error("Output element must have \"type\" property!");
                    return null;
                }

                if (type.Type != JTokenType.String)
                {
                    Logger.Error("Output element \"type\" property must be a string!");
                    return null;
                }

                if (!rollObj.TryGetValue("value", out var value))
                {
                    Logger.Error("Output element must have \"value\" property!");
                    return null;
                }

                if (!rollObj.TryGetValue("rolls", out var numRolls))
                {
                    Logger.Error("Output element must have \"numRolls\" property!");
                    return null;
                }

                if (numRolls.Type != JTokenType.Integer)
                {
                    Logger.Error("Output element \"rolls\" property must be an integer!");
                    return null;
                }

                long numRollsInt = (long)(numRolls as JValue)!.Value!;

                var roll = CreateRoll(((type as JValue)!.Value as string)!, value);

                if (roll is null)
                {
                    Logger.Error("Tried to create an OutputRolls but it was null!");
                    return null;
                }

                for (int j = 0; j < numRollsInt; j++)
                {
                    rollsList.Add(roll);
                }
            }

            if (rollsList.Count == 0)
            {
                Logger.Error("Output cannot have no rolls");
                return null;
            }

            return new Output(rollsList);
        }

        private static OutputEntry? CreateRoll(string type, JToken value)
        {
            if (!_factories.ContainsKey(type))
            {
                Logger.Error($"Couldn't create an OutputRolls of type \"{type}\" because no OutputRolls of that type has been registered!");
                return null;
            }

            return _factories[type](value);
        }

        public static void RegisterOutput(string type, Func<JToken, OutputEntry?> factory)
        {
            if (_factories.ContainsKey(type))
            {
                Logger.Error($"An OutputRolls with type \"{type}\" already exists!");
                return;
            }

            _factories.Add(type, factory);
        }

        private Output(List<OutputEntry> rolls)
        {
            _rolls = rolls;
        }
    }
}