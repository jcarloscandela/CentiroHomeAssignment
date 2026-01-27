using CentiroHomeAssignment.Domain.Entities;
using CentiroHomeAssignment.Application.Validation;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CentiroHomeAssignment.Tests
{
    [TestClass]
    public class OrderValidatorTests
    {
        private IOrderValidator _validator;

        [TestInitialize]
        public void Setup()
        {
            _validator = new OrderValidator();
        }

        [TestMethod]
        public void ValidateOrder_ValidOrder_ReturnsSuccess()
        {
            // Arrange
            var order = CreateValidOrder();

            // Act
            var result = _validator.ValidateOrder(order);

            // Assert
            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(0, result.Errors.Count);
        }

        [TestMethod]
        public void ValidateOrder_NullOrder_ReturnsError()
        {
            // Act
            var result = _validator.ValidateOrder(null);

            // Assert
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Count > 0);
            Assert.IsTrue(result.Errors[0].Contains("null"));
        }

        [TestMethod]
        public void ValidateOrder_MissingOrderNumber_ReturnsError()
        {
            // Arrange
            var order = CreateValidOrder();
            order.OrderNumber = null;

            // Act
            var result = _validator.ValidateOrder(order);

            // Assert
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("Order number")));
        }

        [TestMethod]
        public void ValidateOrder_MissingCustomerName_ReturnsError()
        {
            // Arrange
            var order = CreateValidOrder();
            order.CustomerName = "";

            // Act
            var result = _validator.ValidateOrder(order);

            // Assert
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("Customer name")));
        }

        [TestMethod]
        public void ValidateOrder_MissingCustomerNumber_ReturnsError()
        {
            // Arrange
            var order = CreateValidOrder();
            order.CustomerNumber = "   ";

            // Act
            var result = _validator.ValidateOrder(order);

            // Assert
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("Customer number")));
        }

        [TestMethod]
        public void ValidateOrder_InvalidOrderDate_ReturnsError()
        {
            // Arrange
            var order = CreateValidOrder();
            order.OrderDate = DateTime.MinValue;

            // Act
            var result = _validator.ValidateOrder(order);

            // Assert
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("Order date")));
        }

        [TestMethod]
        public void ValidateOrder_FutureDateTooFar_ReturnsError()
        {
            // Arrange
            var order = CreateValidOrder();
            order.OrderDate = DateTime.Now.AddYears(2);

            // Act
            var result = _validator.ValidateOrder(order);

            // Assert
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("future")));
        }

        [TestMethod]
        public void ValidateOrder_NoOrderLines_ReturnsError()
        {
            // Arrange
            var order = CreateValidOrder();
            order.OrderLines = new List<OrderLine>();

            // Act
            var result = _validator.ValidateOrder(order);

            // Assert
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("at least one order line")));
        }

        [TestMethod]
        public void ValidateOrder_NullOrderLines_ReturnsError()
        {
            // Arrange
            var order = CreateValidOrder();
            order.OrderLines = null;

            // Act
            var result = _validator.ValidateOrder(order);

            // Assert
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("at least one order line")));
        }

        [TestMethod]
        public void ValidateOrderLine_ValidOrderLine_ReturnsSuccess()
        {
            // Arrange
            var orderLine = CreateValidOrderLine();

            // Act
            var result = _validator.ValidateOrderLine(orderLine);

            // Assert
            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(0, result.Errors.Count);
        }

        [TestMethod]
        public void ValidateOrderLine_NullOrderLine_ReturnsError()
        {
            // Act
            var result = _validator.ValidateOrderLine(null, 1);

            // Assert
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors[0].Contains("Order line 1"));
        }

        [TestMethod]
        public void ValidateOrderLine_MissingProductNumber_ReturnsError()
        {
            // Arrange
            var orderLine = CreateValidOrderLine();
            orderLine.ProductNumber = null;

            // Act
            var result = _validator.ValidateOrderLine(orderLine, 1);

            // Assert
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("Product number")));
        }

        [TestMethod]
        public void ValidateOrderLine_MissingProductName_ReturnsError()
        {
            // Arrange
            var orderLine = CreateValidOrderLine();
            orderLine.Name = "";

            // Act
            var result = _validator.ValidateOrderLine(orderLine, 1);

            // Assert
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("Product name")));
        }

        [TestMethod]
        public void ValidateOrderLine_ZeroQuantity_ReturnsError()
        {
            // Arrange
            var orderLine = CreateValidOrderLine();
            orderLine.Quantity = 0;

            // Act
            var result = _validator.ValidateOrderLine(orderLine, 1);

            // Assert
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("Quantity")));
        }

        [TestMethod]
        public void ValidateOrderLine_NegativeQuantity_ReturnsError()
        {
            // Arrange
            var orderLine = CreateValidOrderLine();
            orderLine.Quantity = -5;

            // Act
            var result = _validator.ValidateOrderLine(orderLine, 1);

            // Assert
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("Quantity")));
        }

        [TestMethod]
        public void ValidateOrderLine_ExcessiveQuantity_ReturnsError()
        {
            // Arrange
            var orderLine = CreateValidOrderLine();
            orderLine.Quantity = 20000;

            // Act
            var result = _validator.ValidateOrderLine(orderLine, 1);

            // Assert
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("Quantity") && e.Contains("10,000")));
        }

        [TestMethod]
        public void ValidateOrderLine_NegativePrice_ReturnsError()
        {
            // Arrange
            var orderLine = CreateValidOrderLine();
            orderLine.Price = -10.0m;

            // Act
            var result = _validator.ValidateOrderLine(orderLine, 1);

            // Assert
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("Price") && e.Contains("negative")));
        }

        [TestMethod]
        public void ValidateOrderLine_ExcessivePrice_ReturnsError()
        {
            // Arrange
            var orderLine = CreateValidOrderLine();
            orderLine.Price = 2000000m;

            // Act
            var result = _validator.ValidateOrderLine(orderLine, 1);

            // Assert
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("Price") && e.Contains("1,000,000")));
        }

        [TestMethod]
        public void ValidateOrderLine_InvalidLineNumber_ReturnsError()
        {
            // Arrange
            var orderLine = CreateValidOrderLine();
            orderLine.OrderLineNumber = 0;

            // Act
            var result = _validator.ValidateOrderLine(orderLine, 1);

            // Assert
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Any(e => e.Contains("Order line number")));
        }

        [TestMethod]
        public void ValidateOrder_MultipleInvalidOrderLines_ReturnsMultipleErrors()
        {
            // Arrange
            var order = CreateValidOrder();
            order.OrderLines.Add(new OrderLine
            {
                OrderNumber = order.OrderNumber,
                OrderLineNumber = 0,  // Invalid
                ProductNumber = "",   // Invalid
                Quantity = -1,        // Invalid
                Name = "",            // Invalid
                Price = -5,           // Invalid
                OrderDate = order.OrderDate,
                CustomerName = order.CustomerName,
                CustomerNumber = order.CustomerNumber
            });

            // Act
            var result = _validator.ValidateOrder(order);

            // Assert
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Count >= 5); // At least 5 validation errors
        }

        #region Helper Methods

        private Order CreateValidOrder()
        {
            return new Order
            {
                OrderNumber = "TEST001",
                OrderDate = DateTime.Now,
                CustomerName = "Test Customer",
                CustomerNumber = "CUST001",
                OrderLines = new List<OrderLine>
                {
                    CreateValidOrderLine()
                }
            };
        }

        private OrderLine CreateValidOrderLine()
        {
            return new OrderLine
            {
                OrderNumber = "TEST001",
                OrderLineNumber = 1,
                ProductNumber = "PROD001",
                Quantity = 5,
                Name = "Test Product",
                Description = "Test Description",
                Price = 10.0m,
                ProductGroup = "Test",
                OrderDate = DateTime.Now,
                CustomerName = "Test Customer",
                CustomerNumber = "CUST001"
            };
        }

        #endregion
    }
}
