using FarmSim.Inventory;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FarmSim.UI
{
    public sealed class InventoryCellView : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private Image _frame;
        [SerializeField] private TMP_Text _count;

        public void Show(InventoryItem item, bool selected)
        {
            bool occupied = item.Item != null;
            _icon.sprite = occupied ? item.Item.Icon : null;
            _icon.enabled = occupied;
            _count.text = occupied ? item.NumberInStack.ToString() : string.Empty;
            _frame.enabled = selected;
        }
    }
}
