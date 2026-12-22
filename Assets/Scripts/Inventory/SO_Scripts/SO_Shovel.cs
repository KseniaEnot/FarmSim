using UnityEngine;

[CreateAssetMenu(fileName = "Shovel", menuName = "Scriptable Objects/Shovel")]
public class SO_Shovel : SO_Tool
{
    public override bool Interact(TileFarmData tileFarmData)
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
