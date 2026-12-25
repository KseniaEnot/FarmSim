using FarmSim;
using FarmSim.Inventory;
using System.Collections.Generic;
using Zenject;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace FarmSim.UI
{
    public class InventoryView : MonoBehaviour
    {
        [SerializeField] private GameObject _inventoryAllItemsGO;
        [SerializeField] private GameObject _inventoryActivCelsGO;
        [SerializeField] private GameObject _inventorySlot;
        [SerializeField] private GameObject _inventoryActivCels;
        private IInventory _inventory;
        private GameInputController _inputs;
        private RectTransform _inventoryPanel;
        private RectTransform _inventoryActivCelsPanel;
        private bool _isExpanded;

        private readonly List<InventoryCellView> _cells = new List<InventoryCellView>();
        private readonly List<InventorySlotView> _slots = new List<InventorySlotView>();
        private bool _initialized;
        private int _dragIndex = -1;
        private int _pointerId;
        private InventoryItem _dragItem;
        private int _dragCount;
        private int _dragStrength;
        private GameObject _ghost;
        private RectTransform _ghostRect;
        private Canvas _dragCanvas;
        private int _highlighted = -1;

        [Inject]
        public void Construct(IInventory inventory, GameInputController inputs)
        {
            _inventory = inventory;
            _inputs = inputs;
            _inventory.Changed += UpdateUI;
            _inputs.InventoryRequested += ChangeActivUI;
        }

        private void Start()
        {
            _inventoryPanel = _inventoryAllItemsGO.GetComponent<RectTransform>();
            _inventoryActivCelsPanel = _inventoryActivCelsGO.GetComponent<RectTransform>();

            for (int i = 0; i < _inventory.InventoryCellsCount; i++)
            {
                GameObject obj = Instantiate(_inventoryActivCels, _inventoryActivCelsPanel);
                _cells.Add(obj.GetComponent<InventoryCellView>());
            }

            for (int i = 0; i < _inventory.InventorySystem.InventoryItemsReadOnly.Count; i++)
            {
                GameObject obj = Instantiate(_inventorySlot, _inventoryPanel);
                var slot = obj.GetComponent<InventorySlotView>();
                slot.Bind(this, i);
                _slots.Add(slot);
            }

            _initialized = true;
            SetExpanded(false);
        }

        public void UpdateUI()
        {
            if (!_initialized) return;
            if (_isExpanded) DrawInventory();
            else DrawInventoryCells();
        }

        public void DrawInventoryCells()
        {
            if (!_initialized) return;
            var items = _inventory.InventorySystem.InventoryItemsReadOnly;
            for (int i = 0; i < _cells.Count; i++)
            {
                _cells[i].Show(items[i], i == _inventory.ActiveSlotIndex);
            }
        }

        public void DrawInventory()
        {
            if (!_initialized) return;
            var items = _inventory.InventorySystem.InventoryItemsReadOnly;
            for (int i = 0; i < _slots.Count; i++)
            {
                _slots[i].Show(items[i]);
            }
        }

        public void ChangeActivUI()
        {
            if (!_initialized) return;
            SetExpanded(!_isExpanded);
        }

        private void SetExpanded(bool expanded)
        {
            if (!expanded) CancelDrag();
            _isExpanded = expanded;
            _inventoryAllItemsGO.SetActive(expanded);
            _inventoryActivCelsGO.SetActive(!expanded);
            UpdateUI();
        }

        public void BeginDrag(int index, PointerEventData data)
        {
            if (!_isExpanded || _dragIndex >= 0 || index < 0 || index >= _slots.Count) return;
            var item = _inventory.InventorySystem.InventoryItemsReadOnly[index];
            if (item.Item == null) return;
            var canvas = GetComponentInParent<Canvas>();
            if (canvas == null) canvas = _slots[index].GetComponentInParent<Canvas>();
            if (canvas == null) return;

            _dragCanvas = canvas.rootCanvas;
            _dragIndex = index;
            _pointerId = data.pointerId;
            _dragItem = item;
            _dragCount = item.NumberInStack;
            _dragStrength = item.Strength;
            _ghost = new GameObject("Dragged inventory icon", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            _ghost.transform.SetParent(_dragCanvas.transform, false);
            _ghostRect = _ghost.GetComponent<RectTransform>();
            _ghostRect.sizeDelta = new Vector2(48, 48);
            var image = _ghost.GetComponent<Image>();
            image.sprite = item.Item.Icon;
            image.preserveAspect = true;
            image.raycastTarget = false;
            var group = _ghost.GetComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;
            Drag(data);
        }

        public void Drag(PointerEventData data)
        {
            if (_dragIndex < 0 || data.pointerId != _pointerId || _ghostRect == null || _dragCanvas == null) return;
            var rect = (RectTransform)_dragCanvas.transform;
            var camera = _dragCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _dragCanvas.worldCamera;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, data.position, camera, out var point))
                _ghostRect.localPosition = new Vector3(point.x, point.y, 0);
        }

        public void Hover(int index, PointerEventData data)
        {
            if (_dragIndex < 0 || data.pointerId != _pointerId) return;
            if (_highlighted >= 0) _slots[_highlighted].Highlight(false);
            _highlighted = index;
            _slots[index].Highlight(true);
        }

        public void Drop(int index, PointerEventData data)
        {
            if (!_isExpanded || _dragIndex < 0 || data.pointerId != _pointerId) return;
            int from = _dragIndex;
            var current = _inventory.InventorySystem.InventoryItemsReadOnly[from];
            bool unchanged = ReferenceEquals(current, _dragItem) && current.Item != null &&
                current.NumberInStack == _dragCount && current.Strength == _dragStrength;
            CancelDrag();
            if (unchanged) _inventory.MoveOrMerge(from, index);
        }

        public void EndDrag(PointerEventData data)
        {
            if (_dragIndex >= 0 && data.pointerId == _pointerId) CancelDrag();
        }

        public void SlotDisabled(int index)
        {
            if (_dragIndex == index) CancelDrag();
        }

        public void Split(int index)
        {
            if (_isExpanded && _dragIndex < 0) _inventory.Split(index);
        }

        private void CancelDrag()
        {
            if (_highlighted >= 0 && _highlighted < _slots.Count) _slots[_highlighted].Highlight(false);
            _highlighted = -1;
            _dragIndex = -1;
            _dragItem = null;
            _dragCanvas = null;
            _ghostRect = null;
            if (_ghost != null) Destroy(_ghost);
            _ghost = null;
        }

        private void OnDisable() => CancelDrag();

        private void OnDestroy()
        {
            CancelDrag();
            if (_inventory != null) _inventory.Changed -= UpdateUI;
            if (_inputs != null) _inputs.InventoryRequested -= ChangeActivUI;
        }
    }
}
