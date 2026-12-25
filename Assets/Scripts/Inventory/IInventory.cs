using FarmSim.Farming;
using System;

namespace FarmSim.Inventory
{
    // interface for inventory system, defines methods for interacting with inventory
    public interface IInventory
    {
        event Action Changed;
        bool TryAdd(ItemDefinition item);
        bool MoveOrMerge(int from, int to);
        bool Split(int index);
        InventorySystem InventorySystem { get; }
        int InventoryCellsCount { get; }
        int ActiveSlotIndex { get; }
        public InventoryItem GetActiveItem();
        public bool Interact(FarmCell tileFarmData);
        public void SetActiveSlot(int itemNumber);
    }
}
