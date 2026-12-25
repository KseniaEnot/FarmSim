

namespace FarmSim.Inventory
{
    // class for inventory slot, holds the item and its count and strength
    public class InventoryItem
    {
        private int _numberInStack;
        private int _strength;
        private ItemDefinition _item;
        public int NumberInStack => _numberInStack;
        public int Strength => _strength; // TODO: implement durability system only for tools
        public ItemDefinition Item => _item;

        internal int TransferTo(InventoryItem destination, int requested)
        {
            if (destination == null || destination == this || _item == null ||
                _item is ToolDefinition || requested <= 0 || _item.MaxInStack < 1)
                return 0;
            if (destination._item != null &&
                (destination._item != _item || destination._strength != _strength))
                return 0;

            int amount = System.Math.Min(requested, System.Math.Min(_numberInStack,
                _item.MaxInStack - destination._numberInStack));
            if (amount <= 0) return 0;
            if (destination._item == null)
            {
                destination._item = _item;
                destination._strength = _strength;
            }
            destination._numberInStack += amount;
            _numberInStack -= amount;
            if (_numberInStack == 0)
            {
                _item = null;
                _strength = -1;
            }
            return amount;
        }

        public InventoryItem()
        {
            _numberInStack = 0;
        }

        public bool AddItem(ItemDefinition item)
        {
            if (item == null || item.MaxInStack < 1)
                return false;

            if (_item == null) // slot is empty
            {
                _item = item;
                _numberInStack = 1;
                _strength = item.MaxStrength;
                return true;
            }
            else if (_item == item && !(item is ToolDefinition) && _numberInStack < item.MaxInStack)
            {
                _numberInStack++;
                return true;
            }
            return false; // cannot add item, either different item or stack is full
        }
        public void ReduceStrength()
        {
            if (_strength > 0)
            {
                _strength--;
                // future implementation for broken items
                /*if (_strength == 0)
                {
                    // broken item,
                }*/
            }
        }

        public void ReduceCount()
        {
            if (_numberInStack <= 0)
                return;

            _numberInStack--;
            if (_numberInStack == 0) // slot is empty, reset item and strength
            {
                _item = null;
                _strength = -1;
            }
        }
    }
}
