using FarmSim.Farming;
using UnityEngine;
using System;

namespace FarmSim.Inventory
{
    // entry point for inventory system, holds the inventory system and handles events
    public class InventoryController : MonoBehaviour, IInventory
    {
        public event Action Changed;
        [SerializeField] private int _sizeInventory;
        [SerializeField] private int _countInventoryCells;
        private InventorySystem _inventorySystem;
        private int _activItem; // index of the currently active item in the inventory


        public InventorySystem InventorySystem => _inventorySystem;
        public int InventoryCellsCount => _countInventoryCells;
        public int ActiveSlotIndex => _activItem;

        public InventoryItem GetActiveItem() => _inventorySystem.InventoryItemsReadOnly[_activItem];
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

        public bool TryAdd(ItemDefinition item)
        {
            if (item == null || !_inventorySystem.AddItem(item))
                return false;

            Changed?.Invoke();
            return true;
        }

        public bool MoveOrMerge(int from, int to)
        {
            if (!_inventorySystem.MoveOrMerge(from, to)) return false;
            Changed?.Invoke();
            return true;
        }

        public bool Split(int index)
        {
            if (!_inventorySystem.Split(index)) return false;
            Changed?.Invoke();
            return true;
        }

        public void SetActiveSlot(int itemNumber)
        {
            // protection against setting the active item index outside the range of inventory cells
            if (itemNumber < _countInventoryCells && itemNumber > -1)
            {
                _activItem = itemNumber;
                Changed?.Invoke();
            }
        }

        public bool Interact(FarmCell tileFarmData)
        {
            InventoryItem item = GetActiveItem();

            if (item.Item is ToolDefinition && item.Strength <= 0)
                return false;

            if (item.Item is IInteractableItem interactableItem) // can interact with the item in the active slot
            {
                if (interactableItem.Interact(tileFarmData))
                {
                    if (item.Item is ToolDefinition tool)
                    {
                        item.ReduceStrength();
                    }
                    else if (item.Item is SeedDefinition seed)
                    {
                        item.ReduceCount();
                    }
                    Changed?.Invoke();
                    return true;
                }
            }
            return false;
        }


    }
}
