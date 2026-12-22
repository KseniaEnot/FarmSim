using FarmSim.Farming;
using UnityEngine;

namespace FarmSim.Inventory
{
    public interface IInteractableItem
    {
        public bool Interact(FarmCell tileFarmData);
    }
}
