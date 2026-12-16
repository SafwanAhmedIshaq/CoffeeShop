using System;
using CoffeeShop.Core;

namespace CoffeeShop.App
{
    internal class Program
    {
        private static void Main()
        {
            Menu menu = new Menu(coffeePrice: 350, sandwichPrice: 500);
            CoffeeShopService shop = new CoffeeShopService(menu, new ConsolePaymentProcessor());

            Console.WriteLine("=== Coffee Shop (after refactoring) ===");
            Console.WriteLine(menu.Describe());
            shop.ProcessOrder(new Order("Ali", wantsCoffee: true, wantsSandwich: true));
            Console.WriteLine();

            shop.ProcessOrder(new Order("Sara", wantsCoffee: true, wantsSandwich: false));
            Console.WriteLine();

            Console.WriteLine("Menu updated: Coffee = 400, Sandwich = 550");
            shop.UpdateMenu(400, 550);
            shop.ProcessOrder(new Order("Ahmed", wantsCoffee: true, wantsSandwich: true));
        }
    }
}
