using CentiroHomeAssignment.Domain.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace CentiroHomeAssignment.Tests
{
    [TestClass]
    public class OrderModelTests
    {
        [TestMethod]
        public void Order_TotalAmount_CalculatesCorrectly()
        {
            // Arrange
            var order = new Order
            {
                OrderNumber = "12345",
                OrderDate = DateTime.Now,
                CustomerName = "Test Customer",
                CustomerNumber = "999",
                OrderLines = new List<OrderLine>
                {
                    new OrderLine { Quantity = 2, Price = 10.00m },
                    new OrderLine { Quantity = 3, Price = 5.00m },
                    new OrderLine { Quantity = 1, Price = 25.00m }
                }
            };

            // Act
            var totalAmount = order.TotalAmount;

            // Assert
            Assert.AreEqual(60.00m, totalAmount); // (2*10) + (3*5) + (1*25) = 60
        }

        [TestMethod]
        public void Order_TotalItems_CalculatesCorrectly()
        {
            // Arrange
            var order = new Order
            {
                OrderNumber = "12345",
                OrderDate = DateTime.Now,
                CustomerName = "Test Customer",
                CustomerNumber = "999",
                OrderLines = new List<OrderLine>
                {
                    new OrderLine { Quantity = 2, Price = 10.00m },
                    new OrderLine { Quantity = 3, Price = 5.00m },
                    new OrderLine { Quantity = 1, Price = 25.00m }
                }
            };

            // Act
            var totalItems = order.TotalItems;

            // Assert
            Assert.AreEqual(6, totalItems); // 2 + 3 + 1 = 6
        }

        [TestMethod]
        public void Order_EmptyOrderLines_ReturnsZeroTotals()
        {
            // Arrange
            var order = new Order
            {
                OrderNumber = "12345",
                OrderDate = DateTime.Now,
                CustomerName = "Test Customer",
                CustomerNumber = "999",
                OrderLines = new List<OrderLine>()
            };

            // Act & Assert
            Assert.AreEqual(0m, order.TotalAmount);
            Assert.AreEqual(0, order.TotalItems);
        }

        [TestMethod]
        public void OrderLine_TotalPrice_CalculatesCorrectly()
        {
            // Arrange
            var orderLine = new OrderLine
            {
                Quantity = 5,
                Price = 12.50m
            };

            // Act
            var totalPrice = orderLine.TotalPrice;

            // Assert
            Assert.AreEqual(62.50m, totalPrice);
        }

        [TestMethod]
        public void Order_Constructor_InitializesOrderLines()
        {
            // Act
            var order = new Order();

            // Assert
            Assert.IsNotNull(order.OrderLines);
            Assert.AreEqual(0, order.OrderLines.Count);
        }

        [TestMethod]
        public void Order_WithMultipleOrderLines_CalculatesTotalsCorrectly()
        {
            // Arrange
            var order = new Order
            {
                OrderNumber = "17890",
                OrderDate = new DateTime(2014, 1, 25),
                CustomerName = "Daniel Johansson",
                CustomerNumber = "737268",
                OrderLines = new List<OrderLine>
                {
                    new OrderLine
                    {
                        OrderNumber = "17890",
                        OrderLineNumber = 1,
                        ProductNumber = "123451324A",
                        Quantity = 1,
                        Name = "X-Wing Starfighter",
                        Price = 99.99m,
                        ProductGroup = "Star Wars"
                    },
                    new OrderLine
                    {
                        OrderNumber = "17890",
                        OrderLineNumber = 2,
                        ProductNumber = "4000-AAA",
                        Quantity = 2,
                        Name = "3x2 Red piece",
                        Price = 0.15m,
                        ProductGroup = "Normal"
                    },
                    new OrderLine
                    {
                        OrderNumber = "17890",
                        OrderLineNumber = 3,
                        ProductNumber = "4000-BAA",
                        Quantity = 2,
                        Name = "3x2 Blue piece",
                        Price = 0.15m,
                        ProductGroup = "Normal"
                    },
                    new OrderLine
                    {
                        OrderNumber = "17890",
                        OrderLineNumber = 4,
                        ProductNumber = "4000-CAA",
                        Quantity = 8,
                        Name = "2x2 Red piece",
                        Price = 0.10m,
                        ProductGroup = "Normal"
                    }
                }
            };

            // Act
            var totalAmount = order.TotalAmount;
            var totalItems = order.TotalItems;

            // Assert
            Assert.AreEqual(101.39m, totalAmount); // 99.99 + (2*0.15) + (2*0.15) + (8*0.10)
            Assert.AreEqual(13, totalItems); // 1 + 2 + 2 + 8
        }
    }
}
