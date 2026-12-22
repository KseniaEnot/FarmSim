using UnityEngine;
using UnityEngine.InputSystem;

public class GameInputs : MonoBehaviour
{
    private InputAction _interactAction;
    private InputAction _moveAction;
    private InputAction _openInventoryAction;

    private InputAction _setInventoryActiv1;
    private InputAction _setInventoryActiv2;
    private InputAction _setInventoryActiv3;
    private InputAction _setInventoryActiv4;

    void Start()
    {
        _interactAction = InputSystem.actions.FindAction("Interact");

        _moveAction = InputSystem.actions.FindAction("Move");
        _openInventoryAction = InputSystem.actions.FindAction("Inventory");
        // change activ inventory slot
        _setInventoryActiv1 = InputSystem.actions.FindAction("InventoryActiv1");
        _setInventoryActiv2 = InputSystem.actions.FindAction("InventoryActiv2");
        _setInventoryActiv3 = InputSystem.actions.FindAction("InventoryActiv3");
        _setInventoryActiv4 = InputSystem.actions.FindAction("InventoryActiv4");

    }

    void Update()
    {
        SimpleEventBus.OnMove?.Invoke(_moveAction.ReadValue<Vector2>());
        if (_interactAction.triggered) SimpleEventBus.OnInteract?.Invoke();
        if (_openInventoryAction.triggered) SimpleEventBus.OnOpenInventory?.Invoke();
        // change activ inventory slot
        /*if (_setInventoryActiv1.triggered) SimpleEventBus.SetInventoryActiv1?.Invoke(0);
        else if (_setInventoryActiv2.triggered) SimpleEventBus.SetInventoryActiv2?.Invoke(1);
        else if (_setInventoryActiv3.triggered) SimpleEventBus.SetInventoryActiv3?.Invoke(2);
        else if (_setInventoryActiv4.triggered) SimpleEventBus.SetInventoryActiv4?.Invoke(3);*/
        if (_setInventoryActiv1.triggered)
            SimpleEventBus.SelectInventorySlot?.Invoke(0);
        else if (_setInventoryActiv2.triggered)
            SimpleEventBus.SelectInventorySlot?.Invoke(1);
        else if (_setInventoryActiv3.triggered)
            SimpleEventBus.SelectInventorySlot?.Invoke(2);
        else if (_setInventoryActiv4.triggered)
            SimpleEventBus.SelectInventorySlot?.Invoke(3);
    }
}
