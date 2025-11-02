using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiounitAdventure
{
    public class Inventory
    {
        public List<Item> Items { get; private set; } = new List<Item>();

        public void AddItem(Item item) => Items.Add(item);

        public List<Item> GetItemsByCategory(ItemCategory category)
        {
            if (category == ItemCategory.All)
                return Items;
            return Items.Where(i => i.Category == category).ToList();
        }
    }
}
