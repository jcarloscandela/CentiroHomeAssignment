using CentiroHomeAssignment.Application.DataLoaders;
using CentiroHomeAssignment.Domain.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CentiroHomeAssignment.Tests
{
    /// <summary>
    /// Tests for IDataLoader interface implementations to ensure contract compliance
    /// </summary>
    [TestClass]
    public class IDataLoaderContractTests
    {
        [TestMethod]
        public async Task IDataLoader_LoadOrdersAsync_ReturnsNonNullCollection()
        {
            // Arrange
            var loader = new MockDataLoader();

            // Act
            var result = await loader.LoadOrdersAsync();

            // Assert
            Assert.IsNotNull(result, "LoadOrdersAsync should never return null");
        }

        [TestMethod]
        public async Task IDataLoader_LoadOrdersAsync_ReturnsValidOrders()
        {
            // Arrange
            var loader = new MockDataLoader();

            // Act
            var orders = await loader.LoadOrdersAsync();

            // Assert
            foreach (var order in orders)
            {
                Assert.IsNotNull(order);
                Assert.IsFalse(string.IsNullOrWhiteSpace(order.OrderNumber));
                Assert.IsNotNull(order.OrderLines);
            }
        }

        [TestMethod]
        public async Task IDataLoader_LoadOrdersAsync_AllOrdersHaveOrderLines()
        {
            // Arrange
            var loader = new MockDataLoaderWithMultipleOrders();

            // Act
            var orders = await loader.LoadOrdersAsync();

            // Assert
            foreach (var order in orders)
            {
                Assert.IsTrue(order.OrderLines.Count > 0,
                    $"Order {order.OrderNumber} should have at least one order line");
            }
        }

        [TestMethod]
        public async Task IDataLoader_LoadOrdersAsync_ReturnsEmptyCollectionWhenNoData()
        {
            // Arrange
            var loader = new EmptyDataLoader();

            // Act
            var result = await loader.LoadOrdersAsync();

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count());
        }

        [TestMethod]
        public async Task IDataLoader_LoadOrdersAsync_ConsistentResults()
        {
            // Arrange
            var loader = new MockDataLoader();

            // Act
            var result1 = await loader.LoadOrdersAsync();
            var result2 = await loader.LoadOrdersAsync();

            // Assert
            Assert.AreEqual(result1.Count(), result2.Count(),
                "Multiple calls should return consistent results");
        }

        #region Mock Implementations

        private class MockDataLoader : IDataLoader
        {
            public Task<IEnumerable<Order>> LoadOrdersAsync()
            {
                var order = new Order
                {
                    OrderNumber = "TEST001",
                    OrderDate = DateTime.Now,
                    CustomerName = "Test Customer",
                    CustomerNumber = "CUST001",
                    OrderLines = new List<OrderLine>
                    {
                        new OrderLine
                        {
                            OrderNumber = "TEST001",
                            OrderLineNumber = 1,
                            ProductNumber = "PROD001",
                            Quantity = 1,
                            Name = "Test Product",
                            Description = "Test Description",
                            Price = 10.0m,
                            ProductGroup = "Test",
                            OrderDate = DateTime.Now,
                            CustomerName = "Test Customer",
                            CustomerNumber = "CUST001"
                        }
                    }
                };

                return Task.FromResult<IEnumerable<Order>>(new List<Order> { order });
            }
        }

        private class MockDataLoaderWithMultipleOrders : IDataLoader
        {
            public Task<IEnumerable<Order>> LoadOrdersAsync()
            {
                var orders = new List<Order>
                {
                    CreateTestOrder("TEST001", "CUST001", 2),
                    CreateTestOrder("TEST002", "CUST002", 3),
                    CreateTestOrder("TEST003", "CUST003", 1)
                };

                return Task.FromResult<IEnumerable<Order>>(orders);
            }

            private Order CreateTestOrder(string orderNumber, string customerNumber, int lineCount)
            {
                var order = new Order
                {
                    OrderNumber = orderNumber,
                    OrderDate = DateTime.Now,
                    CustomerName = $"Customer {customerNumber}",
                    CustomerNumber = customerNumber,
                    OrderLines = new List<OrderLine>()
                };

                for (int i = 1; i <= lineCount; i++)
                {
                    order.OrderLines.Add(new OrderLine
                    {
                        OrderNumber = orderNumber,
                        OrderLineNumber = i,
                        ProductNumber = $"PROD{i:D3}",
                        Quantity = i,
                        Name = $"Product {i}",
                        Description = $"Description {i}",
                        Price = i * 10.0m,
                        ProductGroup = "Test",
                        OrderDate = DateTime.Now,
                        CustomerName = $"Customer {customerNumber}",
                        CustomerNumber = customerNumber
                    });
                }

                return order;
            }
        }

        private class EmptyDataLoader : IDataLoader
        {
            public Task<IEnumerable<Order>> LoadOrdersAsync()
            {
                return Task.FromResult<IEnumerable<Order>>(new List<Order>());
            }
        }

        #endregion
    }
}
