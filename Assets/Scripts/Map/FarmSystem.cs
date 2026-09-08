using System.Collections.Generic;
using Zenject;
using UnityEngine;
using UnityEngine.Tilemaps;

// class to manage the farm system, including tile data and interactions with the inventory and visual representation of the farm
public class FarmSystem : MonoBehaviour
{
    [SerializeField] private int _width;
    [SerializeField] private int _height;
    private Dictionary<Vector3Int, TileFarmData> _tileDataMap;

    [SerializeField] private Tilemap _fieldTilemap;
    [SerializeField] private Tilemap _interactTilemap; //seed, rock, tree, etc


    // todo: make system for different types of tiles, e.g., water, plow, etc. and update the tilemap accordingly
    [SerializeField] private Tile _field;
    [SerializeField] private Tile _wetField;
    [SerializeField] private Tile _fieldDig;
    [SerializeField] private Tile _wetFieldDig;

    private IGeterPlayerInfo _playerInteract;
    private IInventory _inventory;
    [Inject]
    public void Construct(IGeterPlayerInfo playerInteract, IInventory inventory)
    {
        _playerInteract = playerInteract;
        _inventory = inventory;
    }

    void Awake()
    {
        _tileDataMap = new Dictionary<Vector3Int, TileFarmData>();
        _tileDataMap.Clear();
        for (int x = -_width; x < _width; x++)
            for (int y = -_height; y < _height; y++)
                if (_fieldTilemap.GetTile(new Vector3Int(x, y, 0)) != null) // check if the tile exists in the tilemap before adding it to the dictionary
                    _tileDataMap[new Vector3Int(x, y, 0)] = new TileFarmData();
    }

    public void TryInteract()
    {
        Vector3Int pos = _fieldTilemap.WorldToCell(_playerInteract.InteractPos()); // get the cell position of the tile to interact with based on the player's interaction position
        if (_tileDataMap.ContainsKey(pos)) // check exists tile to interact with
        {
            _inventory.Interact(_tileDataMap[pos]);
            UpdateTile(pos);
        }
    }

    // todo: make system for different types of tiles, e.g., water, plow, etc. and update the tilemap accordingly
    // update the visual representation of the tile based on its current state (e.g., plowed, watered, seeded)
    private void UpdateTile(Vector3Int pos)
    {
        TileFarmData data = _tileDataMap[pos];
        if (data.IsPlow && data.IsWater) _fieldTilemap.SetTile(pos, _wetFieldDig);
        else if (!data.IsPlow && data.IsWater) _fieldTilemap.SetTile(pos, _wetField);
        else if (data.IsPlow && !data.IsWater) _fieldTilemap.SetTile(pos, _fieldDig);
        else _fieldTilemap.SetTile(pos, _field);

        if (data.Seed != null)
            _interactTilemap.SetTile(pos, data.Seed.GrowthProcess[data.SeedState]);
        else _interactTilemap.SetTile(pos, null);
    }

    private void OnEnable()
    {
        SimpleEventBus.OnInteract += TryInteract;
    }

    private void OnDisable()
    {
        SimpleEventBus.OnInteract -= TryInteract;
    }
}
