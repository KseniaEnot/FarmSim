using FarmSim.Farming;
using UnityEngine;

namespace FarmSim.Inventory
{
    [CreateAssetMenu(fileName = "WateringCan", menuName = "Scriptable Objects/WateringCan")]
    public class WateringCanDefinition : ToolDefinition
    {
        public override bool Interact(FarmCell tileFarmData)
        {
            return tileFarmData != null && tileFarmData.TryWater();
        }
    }
}
