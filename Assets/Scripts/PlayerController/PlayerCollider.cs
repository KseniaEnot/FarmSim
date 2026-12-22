using UnityEngine;
using Zenject;

public class PlayerCollider : MonoBehaviour
{
    private IInventory _inventory;

    [Inject]
    public void Construct(IInventory inventory) => _inventory = inventory;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // todo: collide with different types of items, not just Obj_Item
        Obj_Item item = collision.GetComponent<Obj_Item>();
        if (item != null && _inventory.TryAdd(item.ItemSO))
        {
            item.gameObject.SetActive(false);
            Destroy(item.gameObject);
        }
    }
}
