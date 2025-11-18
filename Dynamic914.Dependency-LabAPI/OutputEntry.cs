using LabApi.Features.Wrappers;
using UnityEngine;

namespace Dynamic914.Dependency
{
    public abstract class OutputEntry
    {
        public abstract void GiveTo(Player player);

        public abstract void Spawn(Vector3 position);
    }
}