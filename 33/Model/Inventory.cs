using RPG_Inventory;

public class Inventory
{
    private readonly List<Item> _items = new List<Item>();
    public List<Item> GetAllItems() => _items.ToList();
    public void ShowInventory()
    {
        if (_items.Count == 0)
        {
            Console.WriteLine("Инвентарь пуст.");
            return;
        }

        Console.WriteLine("--- Инвентарь ---");
        for (int i = 0; i < _items.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_items[i]}");
        }
        Console.WriteLine("-----------------");
    }

    public bool AddItem(string itemName, int quantity = 1)
    {
        if (string.IsNullOrWhiteSpace(itemName))
            return false;

        var existing = _items.Find(x => x.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase));
        if (existing != null)
        {
            existing.Quantity += quantity;
            return true;
        }

        _items.Add(new Item(itemName, quantity));
        return true;
    }

    public bool RemoveItemAt(int index)
    {
        if (index < 0 || index >= _items.Count)
            return false;

        _items.RemoveAt(index);
        return true;
    }
}