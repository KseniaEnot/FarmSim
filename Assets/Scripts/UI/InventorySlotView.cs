using FarmSim.Inventory;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FarmSim.UI
{
    public sealed class InventorySlotView : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TMP_Text _count;

        public void Show(InventoryItem item)
        {
            bool occupied = item.Item != null;
            _icon.sprite = occupied ? item.Item.Icon : null;
            _icon.enabled = occupied;
            _name.text = occupied ? item.Item.Name : string.Empty;
            _count.text = occupied ? item.NumberInStack.ToString() : string.Empty;
        }
    }
}
