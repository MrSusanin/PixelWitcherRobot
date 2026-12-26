using UnityEngine;

namespace PixelWitcher.Inventory
{
    [CreateAssetMenu(menuName = "PixelWitcher/Item", fileName = "NewItem")]
    public class Item : ScriptableObject
    {
        public string itemId;
        public string displayName;
        public Sprite icon;
        public int maxStack = 99;
        public ItemType type = ItemType.Misc;
    }

    public enum ItemType { Weapon, Armor, Consumable, Quest, Misc }
}