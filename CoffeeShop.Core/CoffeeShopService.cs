using System;

namespace CoffeeShop.Core
{
    public class CoffeeShopService
    {
        private readonly Menu _menu;
        private readonly IPaymentProcessor _paymentProcessor;

        public CoffeeShopService(Menu menu, IPaymentProcessor paymentProcessor)
        {
            _menu = menu;
            _paymentProcessor = paymentProcessor;
        }

        // ProcessOrder now only coordinates the steps
        public double ProcessOrder(Order order)
        {
            double total = order.CalculateTotal(_menu);
            PrintReceipt(order, total);
            _paymentProcessor.ProcessPayment(total);
            return total;
        }

        public void UpdateMenu(double coffeePrice, double sandwichPrice)
        {
            _menu.UpdatePrice(MenuItemType.Coffee, coffeePrice);
            _menu.UpdatePrice(MenuItemType.Sandwich, sandwichPrice);
        }

        // Extract Method: printing separated from calculation
        private static void PrintReceipt(Order order, double total)
        {
            Console.WriteLine("Order processed for " + order.CustomerName);
            Console.WriteLine("Total amount to pay: " + total);
        }
    }
}
