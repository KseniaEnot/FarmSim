using System;

// interface for inventory system, defines methods for interacting with inventory
public interface IInventory
{
    event Action Changed;
    bool TryAdd(SO_Item item);
    InventorySystem InventorySystem { get; }
    int InventoryCellsCount { get; }
    int NumberActivItem { get; }
    public InventoryItem GetActivItem();
    public bool Interact(TileFarmData tileFarmData);
    public void SetActivItem(int itemNumber);
}
