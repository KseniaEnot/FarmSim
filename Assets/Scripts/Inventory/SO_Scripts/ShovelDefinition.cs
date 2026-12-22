using FarmSim.Farming;
using UnityEngine;

namespace FarmSim.Inventory
{
    [CreateAssetMenu(fileName = "Shovel", menuName = "Scriptable Objects/Shovel")]
    public class ShovelDefinition : ToolDefinition
    {
        public override bool Interact(FarmCell tileFarmData)
        {
            if (tileFarmData == null)
                return false;

            if (tileFarmData.Seed != null)
            {
                tileFarmData.BreakSeed();
                return true;
            }
            return tileFarmData.TryPlow();
        }
    }
}
