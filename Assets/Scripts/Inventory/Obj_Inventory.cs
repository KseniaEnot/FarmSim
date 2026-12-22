using UnityEngine;
using System;

// entry point for inventory system, holds the inventory system and handles events
public class Obj_Inventory : MonoBehaviour, IInventory
{
    public event Action Changed;
    [SerializeField] private int _sizeInventory;
    [SerializeField] private int _countInventoryCells;
    private InventorySystem _inventorySystem;
    private int _activItem; // index of the currently active item in the inventory


    public InventorySystem InventorySystem => _inventorySystem;
    public int InventoryCellsCount => _countInventoryCells;
    public int NumberActivItem => _activItem;

    public InventoryItem GetActivItem() => _inventorySystem.InventoryItemsReadOnly[_activItem];
    private void OnValidate()
    {
        // protection against setting the number of inventory cells greater than the inventory size
        if (_countInventoryCells > _sizeInventory)
        {
            _countInventoryCells = _sizeInventory;
        }
    }

    void Awake()
    {
        _inventorySystem = new InventorySystem(_sizeInventory);
        _activItem = 0;
    }

    public bool TryAdd(Obj_Item item)
    {
        if (item == null || !_inventorySystem.AddItem(item))
            return false;

        Destroy(item.gameObject); // todo: consider pooling instead of destroying
        Changed?.Invoke();
        return true;
    }

    public void SetActivItem(int itemNumber)
    {
        // protection against setting the active item index outside the range of inventory cells
        if (itemNumber < _countInventoryCells && itemNumber > -1)
        {
            _activItem = itemNumber;
            Changed?.Invoke();
        }
    }

    public void Interact(TileFarmData tileFarmData)
    {
        InventoryItem item = GetActivItem();

        if (item.Item is SO_Tool && item.Strength <= 0)
            return;

        if (item.Item is IInteractableItem interactableItem) // can interact with the item in the active slot
        {
            if (interactableItem.Interact(tileFarmData))
            {
                if (item.Item is SO_Tool tool)
                {
                    item.ReduceStrength();
                }
                else if (item.Item is SO_Seed seed)
                {
                    item.ReduceCount();
                }
                Changed?.Invoke();
            }
        }
    }


}
