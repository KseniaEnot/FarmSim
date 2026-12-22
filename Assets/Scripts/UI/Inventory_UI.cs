using System.Collections.Generic;
using Zenject;
using TMPro;
using UnityEngine.UI;
using UnityEngine;

public class Inventory_UI : MonoBehaviour
{
    [SerializeField] private GameObject _inventoryAllItemsGO;
    [SerializeField] private GameObject _inventoryActivCelsGO;
    [SerializeField] private GameObject _inventorySlot;
    [SerializeField] private GameObject _inventoryActivCels;
    private IInventory _inventory;
    private GameInputs _inputs;
    private RectTransform _inventoryPanel;
    private RectTransform _inventoryActivCelsPanel;
    private bool _isActive;

    private sealed class CellView
    {
        public Image Icon;
        public Image Frame;
        public TMP_Text Count;
    }

    private sealed class SlotView
    {
        public Image Icon;
        public TMP_Text Name;
        public TMP_Text Count;
    }

    private readonly List<CellView> _cells = new List<CellView>();
    private readonly List<SlotView> _slots = new List<SlotView>();
    private bool _initialized;

    [Inject]
    public void Construct(IInventory inventory, GameInputs inputs)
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
            _cells.Add(new CellView
            {
                Icon = obj.transform.Find("InventoryCellImage").GetComponent<Image>(),
                Frame = obj.transform.Find("InventoryCellActite").GetComponent<Image>(),
                Count = obj.transform.Find("InventoryCellCount").GetComponent<TMP_Text>()
            });
        }

        for (int i = 0; i < _inventory.InventorySystem.InventoryItemsReadOnly.Count; i++)
        {
            GameObject obj = Instantiate(_inventorySlot, _inventoryPanel);
            _slots.Add(new SlotView
            {
                Icon = obj.transform.Find("InventorySlotImage").GetComponent<Image>(),
                Name = obj.transform.Find("InventorySlotName").GetComponent<TMP_Text>(),
                Count = obj.transform.Find("InventorySlotCount").GetComponent<TMP_Text>()
            });
        }

        _initialized = true;
        _isActive = false;
        _inventoryAllItemsGO.SetActive(false);
        _inventoryActivCelsGO.SetActive(true);
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (!_initialized) return;
        if (_isActive) DrawInventory();
        else DrawInventoryCells();
    }

    public void DrawInventoryCells()
    {
        if (!_initialized) return;
        var items = _inventory.InventorySystem.InventoryItemsReadOnly;
        for (int i = 0; i < _cells.Count; i++)
        {
            InventoryItem item = items[i];
            bool occupied = item.Item != null;
            CellView cell = _cells[i];
            cell.Icon.sprite = occupied ? item.Item.Icon : null;
            cell.Icon.enabled = occupied;
            cell.Count.text = occupied ? item.NumberInStack.ToString() : string.Empty;
            cell.Frame.enabled = i == _inventory.NumberActivItem;
        }
    }

    public void DrawInventory()
    {
        if (!_initialized) return;
        var items = _inventory.InventorySystem.InventoryItemsReadOnly;
        for (int i = 0; i < _slots.Count; i++)
        {
            InventoryItem item = items[i];
            bool occupied = item.Item != null;
            SlotView slot = _slots[i];
            slot.Icon.sprite = occupied ? item.Item.Icon : null;
            slot.Icon.enabled = occupied;
            slot.Name.text = occupied ? item.Item.Name : string.Empty;
            slot.Count.text = occupied ? item.NumberInStack.ToString() : string.Empty;
        }
    }

    public void ChangeActivUI()
    {
        if (!_initialized) return;
        _isActive = !_isActive;
        _inventoryAllItemsGO.SetActive(_isActive);
        _inventoryActivCelsGO.SetActive(!_isActive);
        UpdateUI();
    }

    private void OnDestroy()
    {
        if (_inventory != null) _inventory.Changed -= UpdateUI;
        if (_inputs != null) _inputs.InventoryRequested -= ChangeActivUI;
    }
}
