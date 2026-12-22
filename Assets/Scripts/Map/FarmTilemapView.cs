using UnityEngine;
using UnityEngine.Tilemaps;

namespace FarmSim.Farming
{
    public sealed class FarmTilemapView
    {
        private readonly Tilemap _fieldMap;
        private readonly Tilemap _interactMap;
        private readonly Tile _field;
        private readonly Tile _wetField;
        private readonly Tile _fieldDig;
        private readonly Tile _wetFieldDig;

        public FarmTilemapView(Tilemap fieldMap, Tilemap interactMap,
            Tile field, Tile wetField, Tile fieldDig, Tile wetFieldDig)
        {
            _fieldMap = fieldMap;
            _interactMap = interactMap;
            _field = field;
            _wetField = wetField;
            _fieldDig = fieldDig;
            _wetFieldDig = wetFieldDig;
        }

        public void Refresh(Vector3Int pos, FarmCell data)
        {
            Tile tile = data.IsPlowed
                ? (data.IsWatered ? _wetFieldDig : _fieldDig)
                : (data.IsWatered ? _wetField : _field);
            _fieldMap.SetTile(pos, tile);

            TileBase plant = data.Seed != null ? data.Seed.GrowthProcess[data.SeedState] : null;
            _interactMap.SetTile(pos, plant);
        }
    }
}
