using System;

namespace CoffeeShop.Core
{
    // Introduce Parameter Object: (customerName, wantsCoffee, wantsSandwich) -> Order
    public class Order
    {
        public Order(string customerName, bool wantsCoffee, bool wantsSandwich)
        {
            if (string.IsNullOrWhiteSpace(customerName))
            {
                throw new ArgumentException("Customer name is required.", nameof(customerName));
            }
            CustomerName = customerName;
            WantsCoffee = wantsCoffee;
            WantsSandwich = wantsSandwich;
        }

        public string CustomerName { get; }
        public bool WantsCoffee { get; }
        public bool WantsSandwich { get; }

        // Extract Method + Move Method: total calculation now belongs to Order
        public double CalculateTotal(Menu menu)
        {
            double total = 0;
            if (WantsCoffee)
            {
                total += menu.GetPrice(MenuItemType.Coffee);
            }
            if (WantsSandwich)
            {
                total += menu.GetPrice(MenuItemType.Sandwich);
            }
            return total;
        }
    }
}
