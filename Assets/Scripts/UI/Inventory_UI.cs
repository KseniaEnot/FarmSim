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

    private RectTransform _inventoryPanel;
    private RectTransform _inventoryActivCelsPanel;
    private bool _isActive;
    private int _activItem;

    [Inject]
    public void Construct(IInventory inventory)
    {
        _inventory = inventory;
    }

    void Start()
    {
        _inventoryPanel = _inventoryAllItemsGO.GetComponent<RectTransform>();
        _inventoryActivCelsPanel = _inventoryActivCelsGO.GetComponent<RectTransform>();
        _isActive = false;
        _inventoryAllItemsGO.SetActive(_isActive);
        _inventoryActivCelsGO.SetActive(!_isActive);
        DrawInventoryCells();
    }

    public void UpdateUI()
    {
        if (_isActive) DrawInventory();
        else DrawInventoryCells();
    }

    // draws the inventory UI with the currently active items in the inventory
    public void DrawInventoryCells()
    {
        _activItem = _inventory.NumberActivItem;

        foreach (Transform child in _inventoryActivCelsPanel)
        {
            Destroy(child.gameObject); // clear the inventory active cells panel before redrawing it
        }

        for (int i = 0; i < _inventory.InventoryCellsCount; i++)
        {
            InventoryItem item = _inventory.InventorySystem.InventoryItemsReadOnly[i];
            GameObject itemObj = Instantiate(_inventoryActivCels);
            itemObj.transform.SetParent(_inventoryActivCelsPanel);
            Image img = itemObj.transform.Find("InventoryCellImage").GetComponent<Image>();
            if (i == _activItem)
            {
                Image frameImg = itemObj.transform.Find("InventoryCellActite").GetComponent<Image>();
                frameImg.enabled = true;
            }
            if (item.Item != null)
            {
                img.enabled = true;
                if (img) img.sprite = item.Item.Icon;
                itemObj.transform.Find("InventoryCellCount").GetComponent<TextMeshProUGUI>().text =
                                                                    item.NumberInStack.ToString();
            }
        }
    }

    // draws the inventory UI with all items in the inventory
    public void DrawInventory()
    {
        foreach (Transform child in _inventoryPanel)
        {
            Destroy(child.gameObject); // clear the inventory panel before redrawing it
        }

        foreach (var inventoryItem in _inventory.InventorySystem.InventoryItemsReadOnly)
        {
            GameObject itemObj = Instantiate(_inventorySlot);
            itemObj.transform.SetParent(_inventoryPanel);
            Image img = itemObj.transform.Find("InventorySlotImage").GetComponent<Image>();
            if (inventoryItem.Item != null)
            {
                img.enabled = true;
                if (img) img.sprite = inventoryItem.Item.Icon;
                itemObj.transform.Find("InventorySlotName").GetComponent<TextMeshProUGUI>().text = inventoryItem.Item.Name;
                itemObj.transform.Find("InventorySlotCount").GetComponent<TextMeshProUGUI>().text = inventoryItem.NumberInStack.ToString();
            }
        }
    }

    public void ChangeActivUI()
    {
        // todo: stop game when inventory is open, and resume when closed
        _isActive = !_isActive;
        _inventoryAllItemsGO.SetActive(_isActive);
        _inventoryActivCelsGO.SetActive(!_isActive);
        if (!_isActive)
            DrawInventoryCells();
        else
            DrawInventory();
    }

    private void OnEnable()
    {
        SimpleEventBus.OnUpdateInventory += UpdateUI;
        SimpleEventBus.OnOpenInventory += ChangeActivUI;
    }

    private void OnDisable()
    {
        SimpleEventBus.OnUpdateInventory -= UpdateUI;
        SimpleEventBus.OnOpenInventory -= ChangeActivUI;
    }
}
