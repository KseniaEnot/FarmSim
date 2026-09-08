using UnityEngine;

// interface for inventory system, defines methods for interacting with inventory
public interface IInventory
{
    InventorySystem InventorySystem { get; }
    int InventoryCellsCount { get; }
    int NumberActivItem { get; }
    public InventoryItem GetActivItem();
    public void Interact(TileFarmData tileFarmData);
    public void SetActivItem(int itemNumber);
}
