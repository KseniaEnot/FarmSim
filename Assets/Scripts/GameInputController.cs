using FarmSim.Farming;
using FarmSim.Inventory;
using FarmSim.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using System;
using System.Collections.Generic;
using Zenject;

namespace FarmSim
{
    public class GameInputController : MonoBehaviour
    {
        public event Action InventoryRequested;
        private IPlayerMovement _player;
        private IInventory _inventory;
        private FarmSystem _farm;

        [Inject]
        public void Construct(IPlayerMovement player, IInventory inventory, FarmSystem farm)
        {
            _player = player;
            _inventory = inventory;
            _farm = farm;
        }
        private InputAction _interactAction;
        private InputAction _moveAction;
        private InputAction _openInventoryAction;

        private readonly List<InputAction> _slotActions = new List<InputAction>();

        void Start()
        {
            _interactAction = InputSystem.actions.FindAction("Interact");

            _moveAction = InputSystem.actions.FindAction("Move");
            _openInventoryAction = InputSystem.actions.FindAction("Inventory");
            for (int i = 0; i < _inventory.InventoryCellsCount; i++)
                _slotActions.Add(InputSystem.actions.FindAction($"InventoryActiv{i + 1}"));

        }

        void Update()
        {
            Vector2 movement = _moveAction.ReadValue<Vector2>();
            _player.Rotate(movement);
            _player.Move(movement);
            if (_interactAction.triggered) _farm.TryInteract();
            if (_openInventoryAction.triggered) InventoryRequested?.Invoke();
            for (int i = 0; i < _slotActions.Count; i++)
                if (_slotActions[i] != null && _slotActions[i].triggered)
                {
                    _inventory.SetActiveSlot(i);
                    break;
                }
        }
    }
}
