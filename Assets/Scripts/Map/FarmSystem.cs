using FarmSim;
using FarmSim.Inventory;
using FarmSim.Player;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using Zenject;

namespace FarmSim.Farming
{
    public class FarmSystem : MonoBehaviour
    {
        [SerializeField] private int _width;
        [SerializeField] private int _height;
        [SerializeField] private Tilemap _fieldTilemap;
        [SerializeField] private Tilemap _interactTilemap;
        [SerializeField] private Tile _field;
        [SerializeField] private Tile _wetField;
        [SerializeField] private Tile _fieldDig;
        [SerializeField] private Tile _wetFieldDig;

        private IPlayerInteractionPosition _playerInteract;
        private IInventory _inventory;
        private FarmModel _model;
        private FarmTilemapView _view;
        private GameClock _clock;

        [Inject]
        public void Construct(IPlayerInteractionPosition playerInteract, IInventory inventory, GameClock clock)
        {
            _playerInteract = playerInteract;
            _inventory = inventory;
            _clock = clock;
            _clock.DayStarted += OnDayStarted;
        }

        private void OnDayStarted(int day) => _model.EndDay();

        private void Awake()
        {
            var cells = new List<Vector3Int>();
            for (int x = -_width; x < _width; x++)
                for (int y = -_height; y < _height; y++)
                {
                    var pos = new Vector3Int(x, y, 0);
                    if (_fieldTilemap.HasTile(pos))
                        cells.Add(pos);
                }

            _model = new FarmModel(cells);
            _view = new FarmTilemapView(_fieldTilemap, _interactTilemap,
                _field, _wetField, _fieldDig, _wetFieldDig);
            _model.CellChanged += _view.Refresh;
        }

        public void TryInteract()
        {
            Vector3Int pos = _fieldTilemap.WorldToCell(_playerInteract.InteractPos());
            _model.TryInteract(pos, _inventory.Interact);
        }

        private void OnDestroy()
        {
            if (_clock != null) _clock.DayStarted -= OnDayStarted;
            if (_model != null) _model.CellChanged -= _view.Refresh;
        }
    }
}
