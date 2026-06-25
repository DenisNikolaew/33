namespace RPG_Inventory
{
    public class Item
    {
        public string Name { get; }
        public int Quantity { get; set; }

        public Item(string name, int quantity = 1)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя предмета не может быть пустым.");

            Name = name;
            Quantity = quantity;
        }

        public override string ToString() => $"{Name} x{Quantity}";
    }
}
