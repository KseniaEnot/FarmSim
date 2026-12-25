using FarmSim.Inventory;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace FarmSim.UI
{
    public sealed class InventorySlotView : MonoBehaviour, IBeginDragHandler, IDragHandler,
        IEndDragHandler, IDropHandler, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TMP_Text _count;
        private InventoryView _owner;
        private int _index;
        private Image _background;
        private Color _normalColor;

        public void Bind(InventoryView owner, int index)
        {
            _owner = owner;
            _index = index;
            _background = GetComponent<Image>();
            if (_background != null) _normalColor = _background.color;
        }

        public void Highlight(bool active)
        {
            if (_background != null)
                _background.color = active ? new Color(0.65f, 0.9f, 0.65f, _normalColor.a) : _normalColor;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
                _owner?.BeginDrag(_index, eventData);
        }

        public void OnDrag(PointerEventData eventData) => _owner?.Drag(eventData);
        public void OnEndDrag(PointerEventData eventData) => _owner?.EndDrag(eventData);
        public void OnDrop(PointerEventData eventData) => _owner?.Drop(_index, eventData);
        public void OnPointerEnter(PointerEventData eventData) => _owner?.Hover(_index, eventData);
        public void OnPointerExit(PointerEventData eventData) => Highlight(false);

        private void OnDisable()
        {
            if (_owner != null) _owner.SlotDisabled(_index);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left && eventData.clickCount == 2 && !eventData.dragging)
                _owner?.Split(_index);
        }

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
