using System;
using System.Collections.Generic;

namespace CoffeeShop.Core
{
    public enum MenuItemType
    {
        Coffee,
        Sandwich
    }

    // Extract Class + Encapsulate Field:
    // prices were public fields of CoffeeShop, now they live (validated) inside Menu
    public class Menu
    {
        private readonly Dictionary<MenuItemType, double> _prices = new Dictionary<MenuItemType, double>();

        public Menu(double coffeePrice, double sandwichPrice)
        {
            UpdatePrice(MenuItemType.Coffee, coffeePrice);
            UpdatePrice(MenuItemType.Sandwich, sandwichPrice);
        }

        public double GetPrice(MenuItemType item)
        {
            return _prices[item];
        }

        // New feature: readable menu for the customer
        public string Describe()
        {
            return "MENU: Coffee = Rs. " + GetPrice(MenuItemType.Coffee)
                 + " | Sandwich = Rs. " + GetPrice(MenuItemType.Sandwich);
        }

        public void UpdatePrice(MenuItemType item, double newPrice)
        {
            if (newPrice < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(newPrice), "Price cannot be negative.");
            }
            _prices[item] = newPrice;
        }
    }
}
