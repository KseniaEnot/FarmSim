using FarmSim.Farming;
using UnityEngine;

namespace FarmSim.Inventory
{
    [CreateAssetMenu(fileName = "Tool", menuName = "Scriptable Objects/Tool")]
    public abstract class ToolDefinition : ItemDefinition, IInteractableItem
    {
        public abstract bool Interact(FarmCell tileFarmData);
    }
}
