using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "Seed", menuName = "Scriptable Objects/Seed")]
public class SO_Seed : SO_Item, IInteractableItem
{
    [SerializeField] private List<TileBase> _growthProcess;
    public IReadOnlyList<TileBase> GrowthProcess => _growthProcess;
    public int GrowthStateCount => _growthProcess?.Count ?? 0;

    public bool HasValidGrowthStages
    {
        get
        {
            if (_growthProcess == null ||
                _growthProcess.Count == 0)
                return false;

            foreach (TileBase tile in _growthProcess)
            {
                if (tile == null)
                    return false;
            }

            return true;
        }
    }
    private void OnValidate()
    {
        if (!HasValidGrowthStages)
        {
            Debug.LogWarning(
                $"Seed '{name}' has invalid growth stages.",
                this);
        }
    }
    public bool Interact(TileFarmData tileFarmData)
    {
        return tileFarmData != null && tileFarmData.TryPlant(this);
    }
}
