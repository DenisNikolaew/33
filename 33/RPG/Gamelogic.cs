using System;
using System.Collections.Generic;
using System.Text;

namespace RPG_Inventory
{
    public class GameLogic
    {
        public Hero _hero;

        public GameLogic(Hero hero)
        {
            _hero = hero;
        }

        public void Run()
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("\nRPG Инвентарь (консоль)");
                Console.WriteLine("1. Показать инвентарь");
                Console.WriteLine("2. Подобрать предмет");
                Console.WriteLine("3. Удалить предмет по номеру");
                Console.WriteLine("4. Выход");
                Console.Write("Выберите действие: ");

                var input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        _hero.Inventory.ShowInventory();
                        break;

                    case "2":
                        Console.Write("Введите название предмета: ");
                        var name = Console.ReadLine();
                        Console.Write("Количество (по умолчанию 1): ");
                        var qStr = Console.ReadLine();
                        int.TryParse(qStr, out int qty);
                        if (qty <= 0) qty = 1;

                        if (_hero.Inventory.AddItem(name, qty))
                            Console.WriteLine($"Предмет '{name}' добавлен.");
                        else
                            Console.WriteLine("Не удалось добавить предмет.");
                        break;

                    case "3":
                        _hero.Inventory.ShowInventory();
                        Console.Write("Введите номер предмета для удаления: ");
                        if (int.TryParse(Console.ReadLine(), out int idx))
                        {
                            if (_hero.Inventory.RemoveItemAt(idx - 1))
                                Console.WriteLine("Предмет удалён.");
                            else
                                Console.WriteLine("Недопустимый номер.");
                        }
                        else
                        {
                            Console.WriteLine("Введите число.");
                        }
                        break;

                    case "4":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Неверная команда.");
                        break;
                }
            }
        }
    } 
}