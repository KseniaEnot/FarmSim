using UnityEngine;

[CreateAssetMenu(fileName = "Shovel", menuName = "Scriptable Objects/Shovel")]
public class SO_Shovel : SO_Tool
{
    public override bool Interact(TileFarmData tileFarmData)
    {
        if (tileFarmData.Seed == null && !tileFarmData.IsPlow) // seed is not planted and tile is not plowed, plow it
        {
            tileFarmData.IsPlow = true;
            return true;
        }
        else if (tileFarmData.Seed != null) // seed is planted, break it
        {
            tileFarmData.BreakSeed();
            return true;
        }
        return false;
    }
}
