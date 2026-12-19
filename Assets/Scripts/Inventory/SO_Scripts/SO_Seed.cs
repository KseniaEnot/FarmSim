using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "Seed", menuName = "Scriptable Objects/Seed")]
public class SO_Seed : SO_Item, IInteractableItem
{
    [SerializeField] private List<TileBase> _growthProcess;
    public List<TileBase> GrowthProcess => _growthProcess;
    public int GrowthStateCount => _growthProcess.Count;

    private void OnValidate()
    {
        if (_growthProcess == null || _growthProcess.Count == 0)
        {
            Debug.LogWarning("Seed must have at least one growth stage.", this);
            return;
        }

        for (int i = 0; i < _growthProcess.Count; i++)
        {
            if (_growthProcess[i] == null)
                Debug.LogWarning($"Growth stage {i} has no tile.", this);
        }
    }
    public bool Interact(TileFarmData tileFarmData)
    {
        if (_growthProcess != null && _growthProcess.Count > 0 && tileFarmData.Seed == null && tileFarmData.IsPlow)
        {
            tileFarmData.Plant(this);
            return true;
        }
        return false;
    }
}
