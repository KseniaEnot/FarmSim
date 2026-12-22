using FarmSim;
using FarmSim.Inventory;
using System.Collections.Generic;
using Zenject;
using UnityEngine;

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
                _slots.Add(obj.GetComponent<InventorySlotView>());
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
            _isExpanded = expanded;
            _inventoryAllItemsGO.SetActive(expanded);
            _inventoryActivCelsGO.SetActive(!expanded);
            UpdateUI();
        }

        private void OnDestroy()
        {
            if (_inventory != null) _inventory.Changed -= UpdateUI;
            if (_inputs != null) _inputs.InventoryRequested -= ChangeActivUI;
        }
    }
}
