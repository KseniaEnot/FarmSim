using UnityEngine;
using UnityEngine.InputSystem;
using System;
using Zenject;

public class GameInputs : MonoBehaviour
{
    public event Action InventoryRequested;
    private IMoveable _player;
    private IInventory _inventory;
    private FarmSystem _farm;

    [Inject]
    public void Construct(IMoveable player, IInventory inventory, FarmSystem farm)
    {
        _player = player;
        _inventory = inventory;
        _farm = farm;
    }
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
        Vector2 movement = _moveAction.ReadValue<Vector2>();
        _player.Rotate(movement);
        _player.Move(movement);
        if (_interactAction.triggered) _farm.TryInteract();
        if (_openInventoryAction.triggered) InventoryRequested?.Invoke();
        if (_setInventoryActiv1.triggered)
            _inventory.SetActivItem(0);
        else if (_setInventoryActiv2.triggered)
            _inventory.SetActivItem(1);
        else if (_setInventoryActiv3.triggered)
            _inventory.SetActivItem(2);
        else if (_setInventoryActiv4.triggered)
            _inventory.SetActivItem(3);
    }
}
