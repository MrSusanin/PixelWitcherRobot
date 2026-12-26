using System.Collections.Generic;
using UnityEngine;

namespace PixelWitcher.Inventory
{
    public class Inventory : MonoBehaviour
    {
        public int capacity = 24;
        private readonly List<ItemStack> _slots = new();

        public IReadOnlyList<ItemStack> Slots => _slots;

        public bool Add(Item item, int amount = 1)
        {
            // stack into existing
            foreach (var s in _slots)
            {
                if (s.item == item && s.count < item.maxStack)
                {
                    int space = item.maxStack - s.count;
                    int add = Mathf.Min(space, amount);
                    s.count += add;
                    amount -= add;
                    if (amount <= 0) return true;
                }
            }
            // new slot
            while (amount > 0 && _slots.Count < capacity)
            {
                int add = Mathf.Min(item.maxStack, amount);
                _slots.Add(new ItemStack { item = item, count = add });
                amount -= add;
            }
            return amount <= 0;
        }

        public bool Remove(Item item, int amount = 1)
        {
            for (int i = _slots.Count - 1; i >= 0; i--)
            {
                if (_slots[i].item != item) continue;
                int take = Mathf.Min(_slots[i].count, amount);
                _slots[i].count -= take;
                amount -= take;
                if (_slots[i].count <= 0) _slots.RemoveAt(i);
                if (amount <= 0) return true;
            }
            return amount <= 0;
        }

        public bool Has(Item item, int amount = 1)
        {
            int have = 0;
            foreach (var s in _slots) if (s.item == item) have += s.count;
            return have >= amount;
        }
    }

    [System.Serializable]
    public class ItemStack
    {
        public Item item;
        public int count;
    }
}