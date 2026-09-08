using UnityEngine;

public class PlayerCollider : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // todo: collide with different types of items, not just Obj_Item
        Obj_Item item = collision.GetComponent<Obj_Item>();
        if (collision.GetComponent<Obj_Item>() != null)
        {
            item.Take();
        }
    }
}
