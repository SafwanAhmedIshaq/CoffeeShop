using System;

namespace CoffeeShop.Core
{
    // Extract Interface: CoffeeShop depends on an abstraction, not on Console
    public interface IPaymentProcessor
    {
        void ProcessPayment(double amount);
    }

    public class ConsolePaymentProcessor : IPaymentProcessor
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine("Processing payment of " + amount);
        }
    }
}
