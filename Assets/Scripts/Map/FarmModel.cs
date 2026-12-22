using System;
using System.Collections.Generic;
using UnityEngine;

namespace FarmSim.Farming
{
    public sealed class FarmModel
    {
        private readonly Dictionary<Vector3Int, FarmCell> _cells =
            new Dictionary<Vector3Int, FarmCell>();

        public event Action<Vector3Int, FarmCell> CellChanged;

        public FarmModel(IEnumerable<Vector3Int> cells)
        {
            foreach (var pos in cells)
                _cells[pos] = new FarmCell();
        }

        public bool TryInteract(Vector3Int pos, Func<FarmCell, bool> interact)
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
}
