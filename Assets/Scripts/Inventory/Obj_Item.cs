using UnityEngine;

public class Obj_Item : MonoBehaviour
{
    // todo: add fabric to create items with different properties, like durability, count, etc.
    // todo: change SO_Item to InventoryItem to have count and strength in the item itself 


    [SerializeField] private SO_Item _itemSO;
    public SO_Item ItemSO => _itemSO;

    ///todo: to future fabric, to create items with different properties, like durability, count, etc.
    public void Spawn(Vector2 pos)
    {
        Debug.Log("Spawn : " + _itemSO.Name);
        // init _itemSO
        // set icon
        // start ainimation
    }
}
