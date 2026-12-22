using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class FarmModel
{
    private readonly Dictionary<Vector3Int, TileFarmData> _cells =
        new Dictionary<Vector3Int, TileFarmData>();

    public event Action<Vector3Int, TileFarmData> CellChanged;

    public FarmModel(IEnumerable<Vector3Int> cells)
    {
        foreach (var pos in cells)
            _cells[pos] = new TileFarmData();
    }

    public bool TryInteract(Vector3Int pos, Func<TileFarmData, bool> interact)
    {
        if (!_cells.TryGetValue(pos, out var cell) || !interact(cell))
            return false;

        CellChanged?.Invoke(pos, cell);
        return true;
    }

    public void EndDay()
    {
        foreach (var entry in _cells)
            if (entry.Value.EndDay())
                CellChanged?.Invoke(entry.Key, entry.Value);
    }
}
