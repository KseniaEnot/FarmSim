using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "Seed", menuName = "Scriptable Objects/Seed")]
public class SO_Seed : SO_Item, IInteractableItem
{
    [SerializeField] private List<TileBase> _growthProcess;
    public List<TileBase> GrowthProcess => _growthProcess;
    public int GrowthStateCount => _growthProcess.Count;

    public bool Interact(TileFarmData tileFarmData)
    {
        if (tileFarmData.Seed == null && tileFarmData.IsPlow)
        {
            tileFarmData.Plant(this);
            return true;
        }
        return false;
    }
}
