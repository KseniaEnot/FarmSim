using UnityEngine;

namespace FarmSim.Inventory
{
    public class WorldItem : MonoBehaviour
    {
        // todo: add fabric to create items with different properties, like durability, count, etc.
        // todo: change ItemDefinition to InventoryItem to have count and strength in the item itself 


        [SerializeField] private ItemDefinition _itemSO;
        public ItemDefinition ItemSO => _itemSO;

        ///todo: to future fabric, to create items with different properties, like durability, count, etc.
        public void Spawn(Vector2 pos)
        {
            Debug.Log("Spawn : " + _itemSO.Name);
            // init _itemSO
            // set icon
            // start ainimation
        }
    }
}
