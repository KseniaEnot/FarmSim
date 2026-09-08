using UnityEngine;

[CreateAssetMenu(fileName = "WateringCan", menuName = "Scriptable Objects/WateringCan")]
public class SO_WateringCan : SO_Tool
{
    public override bool Interact(TileFarmData tileFarmData)
    {
        tileFarmData.IsWater = true; // set the tile as watered
        return true;
    }
}
