using UnityEngine;
using System.Collections.Generic;

namespace FarmSim.Inventory
{
    // Class for inventory system, which manages the inventory items and their interactions
    public class InventorySystem
    {
        private int _inventorySize;
        private InventoryItem[] InventoryItems; // array of inventory items
        public IReadOnlyList<InventoryItem> InventoryItemsReadOnly => InventoryItems;

        public InventorySystem(int inventorySize)
        {
            _inventorySize = inventorySize;
            InventoryItems = new InventoryItem[_inventorySize];
            for (int i = 0; i < InventoryItems.Length; i++)
            {
                if (InventoryItems[i] == null)
                {
                    InventoryItems[i] = new InventoryItem();
                }
            }
        }

        public bool AddItem(ItemDefinition item)
        {
            if (item == null || item.MaxInStack < 1)
                return false;

            for (int i = 0; i < InventoryItems.Length; i++)
            {
                // check if the item can be stacked with an existing item in the inventory
                if (InventoryItems[i].Item == item && InventoryItems[i].AddItem(item))
                {
                    return true;
                }
            }
            for (int i = 0; i < InventoryItems.Length; i++)
            {
                // check if there is an empty slot in the inventory
                if (InventoryItems[i].Item == null)
                {
                    InventoryItems[i].AddItem(item);
                    return true;
                }
            }
            return false;
        }

        public void DebugItems()
        {
            string strLog = "";
            for (int i = 0; i < InventoryItems.Length; i++)
            {
                strLog += "Item [" + i + "] : " + InventoryItems[i].Item?.Name +
                        ", count: " + InventoryItems[i].NumberInStack + '\n';
            }
            Debug.Log(strLog);
        }

    }
}
