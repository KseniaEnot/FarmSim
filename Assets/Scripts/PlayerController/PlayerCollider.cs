using FarmSim.Inventory;
using UnityEngine;
using Zenject;

namespace FarmSim.Player
{
    public class PlayerCollider : MonoBehaviour
    {
        private IInventory _inventory;

        [Inject]
        public void Construct(IInventory inventory) => _inventory = inventory;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            // todo: collide with different types of items, not just WorldItem
            WorldItem item = collision.GetComponent<WorldItem>();
            if (item != null && _inventory.TryAdd(item.ItemSO))
            {
                item.gameObject.SetActive(false);
                Destroy(item.gameObject);
            }
        }
    }
}
