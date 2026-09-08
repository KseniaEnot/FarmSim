using UnityEngine;

public class Obj_Item : MonoBehaviour, ITakable
{
    // todo: add fabric to create items with different properties, like durability, count, etc.
    // todo: change SO_Item to InventoryItem to have count and strength in the item itself 


    [SerializeField] private SO_Item _itemSO;
    public SO_Item ItemSO => _itemSO;

    public void Take()
    {
        SimpleEventBus.OnGetItem?.Invoke(this);
    }

    ///todo: to future fabric, to create items with different properties, like durability, count, etc.
    public void Spawn(Vector2 pos)
    {
        Debug.Log("Spawn : " + _itemSO.Name);
        // init _itemSO
        // set icon
        // start ainimation
    }

    // if two or more items close to each other, they can be stacked into one item with increased count and strength
    public void StackItems()
    {
        Debug.Log("StackItems : " + _itemSO.Name);
    }
}
