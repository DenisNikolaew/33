
namespace RPG_Inventory
{
    public class Hero
    {
        public string Name { get; }
        public Inventory Inventory { get; }

        public Hero(string name)
        {
            Name = name;
            Inventory = new Inventory();
        }
    }
}
