using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using CoffeeShop.Core;

namespace CoffeeShop.Tests
{
    // Test double (fake): records the amount instead of printing it
    public class FakePaymentProcessor : IPaymentProcessor
    {
        public double LastAmount { get; private set; } = -1;
        public int TimesCalled { get; private set; }

        public void ProcessPayment(double amount)
        {
            LastAmount = amount;
            TimesCalled++;
        }
    }

    [TestClass]
    public class AmountCalculationTests
    {
        private Menu _menu;

        [TestInitialize]
        public void Setup()
        {
            _menu = new Menu(coffeePrice: 350, sandwichPrice: 500);
        }

        // TC-01 .. TC-04: every combination of items (data-driven)
        [DataTestMethod]
        [DataRow(true, true, 850.0)]     // coffee + sandwich
        [DataRow(true, false, 350.0)]    // coffee only
        [DataRow(false, true, 500.0)]    // sandwich only
        [DataRow(false, false, 0.0)]     // nothing selected
        public void CalculateTotal_ItemCombinations_ReturnsCorrectAmount(
            bool wantsCoffee, bool wantsSandwich, double expected)
        {
            // Arrange
            Order order = new Order("Ali", wantsCoffee, wantsSandwich);

            // Act
            double total = order.CalculateTotal(_menu);

            // Assert
            Assert.AreEqual(expected, total, 0.001);
        }

        // TC-05: total uses the updated prices
        [TestMethod]
        public void CalculateTotal_AfterMenuUpdate_UsesNewPrices()
        {
            _menu.UpdatePrice(MenuItemType.Coffee, 400);
            _menu.UpdatePrice(MenuItemType.Sandwich, 550);
            Order order = new Order("Sara", true, true);

            double total = order.CalculateTotal(_menu);

            Assert.AreEqual(950.0, total, 0.001);
        }

        // TC-06: boundary - a free item (price 0) is allowed
        [TestMethod]
        public void UpdatePrice_ZeroPrice_IsAccepted()
        {
            _menu.UpdatePrice(MenuItemType.Coffee, 0);
            Order order = new Order("Ahmed", true, false);

            Assert.AreEqual(0.0, order.CalculateTotal(_menu), 0.001);
        }

        // TC-07: boundary - negative price is rejected
        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void UpdatePrice_NegativePrice_ThrowsException()
        {
            _menu.UpdatePrice(MenuItemType.Sandwich, -1);
        }

        // TC-08: decimal prices are added correctly
        [TestMethod]
        public void CalculateTotal_DecimalPrices_ReturnsExactSum()
        {
            Menu menu = new Menu(coffeePrice: 249.50, sandwichPrice: 399.75);
            Order order = new Order("Hina", true, true);

            Assert.AreEqual(649.25, order.CalculateTotal(menu), 0.001);
        }

        // TC-09: ProcessOrder charges exactly the calculated amount once
        [TestMethod]
        public void ProcessOrder_ChargesCalculatedTotalOnce()
        {
            FakePaymentProcessor payment = new FakePaymentProcessor();
            CoffeeShopService shop = new CoffeeShopService(_menu, payment);

            double total = shop.ProcessOrder(new Order("Bilal", true, true));

            Assert.AreEqual(850.0, total, 0.001);
            Assert.AreEqual(850.0, payment.LastAmount, 0.001);
            Assert.AreEqual(1, payment.TimesCalled);
        }

        // TC-10: an order without a customer name is invalid
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void NewOrder_EmptyCustomerName_ThrowsException()
        {
            new Order("", true, false);
        }
    }
}
