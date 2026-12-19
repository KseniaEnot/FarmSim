using UnityEngine;

[CreateAssetMenu(fileName = "WateringCan", menuName = "Scriptable Objects/WateringCan")]
public class SO_WateringCan : SO_Tool
{
    public override bool Interact(TileFarmData tileFarmData)
    {
        if (tileFarmData.IsWater)
            return false;

        tileFarmData.IsWater = true;
        return true;
    }
}
