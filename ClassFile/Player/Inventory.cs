namespace BulletHell
{
    public class InventorySpace
    {
        // Keep the raw list field private to maintain clean encapsulation
        private List<Item> _items;

        public InventorySpace()
        {
            _items = new List<Item>();
        }

        // ✅ ADD THIS PROPERTY: Exposes the items list safely to other classes
        public List<Item> Items
        {
            get { return _items; }
        }

        public void PutItem(Item item)
        {
            _items.Add(item);
        }

        public bool HasItem(string id)
        {
            foreach (Item loot in _items)
            {
                if (loot.AreYou(id))
                {
                    return true;
                }
            }
            return false;
        }

        public Item? Take(string id)
        {
            foreach (Item loot in _items)
            {
                if (loot.FirstId == id)
                {
                    _items.Remove(loot);
                    return loot;
                }
            }
            return null;
        }

        public Item? Fetch(string id)
        {
            foreach (Item loot in _items)
            {
                if (loot.AreYou(id) is true)
                {
                    return loot;
                }
            }
            return null;
        }

        public void Put_ItemWithLimit(Item itm)
        {
            if (_items.Count < 3)
            {
                _items.Add(itm);
            }
            else
            {
                while (_items.Count >= 3)
                {
                    _items.RemoveAt(2); 
                }
                _items.Add(itm);
            }
        }

        public int Count
        {
            get { return _items.Count; }
        }

        public string ItemList
        {
            get
            {
                string list = string.Empty;
                List<string> ItemDescriptionList = new List<string>();
                foreach (Item item in _items)
                {
                    ItemDescriptionList.Add(item.ShortDescription);
                }
                list = string.Join(",", ItemDescriptionList);
                return list;
            }
        }
    }
}