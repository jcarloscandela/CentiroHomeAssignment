using CentiroHomeAssignment.Application.DTOs;
using CentiroHomeAssignment.Domain.Entities;
using CentiroHomeAssignment.Domain.Interfaces;
using CentiroHomeAssignment.Application.Services;
using CentiroHomeAssignment.Application.Validation;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CentiroHomeAssignment.Tests
{
    [TestClass]
    public class OrderServiceTests
    {
        private Mock<IOrderRepository> _mockRepository;
        private Mock<IOrderValidator> _mockValidator;
        private IOrderService _orderService;

        [TestInitialize]
        public void Setup()
        {
            _mockRepository = new Mock<IOrderRepository>();
            _mockValidator = new Mock<IOrderValidator>();
            _orderService = new OrderService(_mockRepository.Object, _mockValidator.Object);
        }

        [TestMethod]
        public async Task GetAllOrdersAsync_ReturnsAllOrders()
        {
            // Arrange
            var expectedOrders = GetTestOrders();
            _mockRepository.Setup(r => r.GetAllOrdersAsync()).ReturnsAsync(expectedOrders);

            // Act
            var result = await _orderService.GetAllOrdersAsync();

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Count());
            Assert.IsInstanceOfType(result.First(), typeof(OrderDto));
            _mockRepository.Verify(r => r.GetAllOrdersAsync(), Times.Once);
        }

        [TestMethod]
        public async Task GetOrderByNumberAsync_ValidOrderNumber_ReturnsOrder()
        {
            // Arrange
            var orderNumber = "17890";
            var expectedOrder = GetTestOrders().First();
            _mockRepository.Setup(r => r.GetOrderByNumberAsync(orderNumber)).ReturnsAsync(expectedOrder);

            // Act
            var result = await _orderService.GetOrderByNumberAsync(orderNumber);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(orderNumber, result.OrderNumber);
            Assert.IsInstanceOfType(result, typeof(OrderDto));
            _mockRepository.Verify(r => r.GetOrderByNumberAsync(orderNumber), Times.Once);
        }

        [TestMethod]
        public async Task GetOrderByNumberAsync_EmptyOrderNumber_ReturnsNull()
        {
            // Act
            var result = await _orderService.GetOrderByNumberAsync("");

            // Assert
            Assert.IsNull(result);
            _mockRepository.Verify(r => r.GetOrderByNumberAsync(It.IsAny<string>()), Times.Never);
        }

        [TestMethod]
        public async Task CreateOrderAsync_ValidOrder_ReturnsOrderDto()
        {
            // Arrange
            var createOrderDto = new CreateOrderDto
            {
                OrderNumber = "99999",
                OrderDate = DateTime.Now,
                CustomerName = "Test Customer",
                CustomerNumber = "12345",
                OrderLines = new List<CreateOrderLineDto>
                {
                    new CreateOrderLineDto
                    {
                        OrderLineNumber = 1,
                        ProductNumber = "TEST-001",
                        Name = "Test Product",
                        Quantity = 1,
                        Price = 10.00m,
                        ProductGroup = "Test"
                    }
                }
            };

            var createdOrder = new Order
            {
                OrderNumber = "99999",
                OrderDate = createOrderDto.OrderDate,
                CustomerName = "Test Customer",
                CustomerNumber = "12345",
                OrderLines = new List<OrderLine>
                {
                    new OrderLine
                    {
                        OrderNumber = "99999",
                        OrderLineNumber = 1,
                        ProductNumber = "TEST-001",
                        Name = "Test Product",
                        Quantity = 1,
                        Price = 10.00m,
                        ProductGroup = "Test"
                    }
                }
            };

            _mockValidator.Setup(v => v.ValidateOrder(It.IsAny<Order>()))
                .Returns(new ValidationResult());
            
            // Setup sequence: first call returns null (check if exists), second call returns the created order
            var setupSequence = _mockRepository.SetupSequence(r => r.GetOrderByNumberAsync(createOrderDto.OrderNumber));
            setupSequence.ReturnsAsync((Order?)null);
            setupSequence.ReturnsAsync(createdOrder);
            
            _mockRepository.Setup(r => r.AddOrderAsync(It.IsAny<Order>())).ReturnsAsync(true);

            // Act
            var result = await _orderService.CreateOrderAsync(createOrderDto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(createOrderDto.OrderNumber, result.OrderNumber);
            Assert.IsInstanceOfType(result, typeof(OrderDto));
            _mockRepository.Verify(r => r.AddOrderAsync(It.IsAny<Order>()), Times.Once);
        }

        [TestMethod]
        public async Task CreateOrderAsync_DuplicateOrderNumber_ReturnsNull()
        {
            // Arrange
            var existingOrder = GetTestOrders().First();
            var createOrderDto = new CreateOrderDto
            {
                OrderNumber = existingOrder.OrderNumber,
                OrderDate = existingOrder.OrderDate,
                CustomerName = existingOrder.CustomerName,
                CustomerNumber = existingOrder.CustomerNumber,
                OrderLines = new List<CreateOrderLineDto>()
            };

            _mockValidator.Setup(v => v.ValidateOrder(It.IsAny<Order>()))
                .Returns(new ValidationResult());
            _mockRepository.Setup(r => r.GetOrderByNumberAsync(existingOrder.OrderNumber)).ReturnsAsync(existingOrder);

            // Act
            var result = await _orderService.CreateOrderAsync(createOrderDto);

            // Assert
            Assert.IsNull(result);
            _mockRepository.Verify(r => r.AddOrderAsync(It.IsAny<Order>()), Times.Never);
        }

        [TestMethod]
        public async Task UpdateOrderAsync_ValidOrder_ReturnsTrue()
        {
            // Arrange
            var existingOrder = GetTestOrders().First();
            var updateOrderDto = new CreateOrderDto
            {
                OrderNumber = existingOrder.OrderNumber,
                OrderDate = existingOrder.OrderDate,
                CustomerName = "Updated Customer",
                CustomerNumber = existingOrder.CustomerNumber,
                OrderLines = new List<CreateOrderLineDto>
                {
                    new CreateOrderLineDto
                    {
                        OrderLineNumber = 1,
                        ProductNumber = "TEST-001",
                        Name = "Test Product",
                        Quantity = 1,
                        Price = 10.00m,
                        ProductGroup = "Test"
                    }
                }
            };

            _mockValidator.Setup(v => v.ValidateOrder(It.IsAny<Order>()))
                .Returns(new ValidationResult());
            _mockRepository.Setup(r => r.GetOrderByNumberAsync(existingOrder.OrderNumber)).ReturnsAsync(existingOrder);
            _mockRepository.Setup(r => r.UpdateOrderAsync(It.IsAny<Order>())).ReturnsAsync(true);

            // Act
            var result = await _orderService.UpdateOrderAsync(existingOrder.OrderNumber, updateOrderDto);

            // Assert
            Assert.IsTrue(result);
            _mockRepository.Verify(r => r.UpdateOrderAsync(It.IsAny<Order>()), Times.Once);
        }

        [TestMethod]
        public async Task UpdateOrderAsync_NonExistentOrder_ReturnsFalse()
        {
            // Arrange
            var orderNumber = "99999";
            var updateOrderDto = new CreateOrderDto
            {
                OrderNumber = orderNumber,
                OrderDate = DateTime.Now,
                CustomerName = "Test Customer",
                CustomerNumber = "12345",
                OrderLines = new List<CreateOrderLineDto>()
            };

            _mockValidator.Setup(v => v.ValidateOrder(It.IsAny<Order>()))
                .Returns(new ValidationResult());
            _mockRepository.Setup(r => r.GetOrderByNumberAsync(orderNumber)).ReturnsAsync((Order)null);

            // Act
            var result = await _orderService.UpdateOrderAsync(orderNumber, updateOrderDto);

            // Assert
            Assert.IsFalse(result);
            _mockRepository.Verify(r => r.UpdateOrderAsync(It.IsAny<Order>()), Times.Never);
        }

        [TestMethod]
        public async Task UpdateOrderAsync_OrderNumberMismatch_ReturnsFalse()
        {
            // Arrange
            var orderNumber = "17890";
            var updateOrderDto = new CreateOrderDto
            {
                OrderNumber = "99999", // Different order number
                OrderDate = DateTime.Now,
                CustomerName = "Test Customer",
                CustomerNumber = "12345",
                OrderLines = new List<CreateOrderLineDto>()
            };

            // Act
            var result = await _orderService.UpdateOrderAsync(orderNumber, updateOrderDto);

            // Assert
            Assert.IsFalse(result);
            _mockRepository.Verify(r => r.UpdateOrderAsync(It.IsAny<Order>()), Times.Never);
        }

        [TestMethod]
        public async Task DeleteOrderAsync_ValidOrderNumber_ReturnsTrue()
        {
            // Arrange
            var orderNumber = "17890";
            _mockRepository.Setup(r => r.DeleteOrderAsync(orderNumber)).ReturnsAsync(true);

            // Act
            var result = await _orderService.DeleteOrderAsync(orderNumber);

            // Assert
            Assert.IsTrue(result);
            _mockRepository.Verify(r => r.DeleteOrderAsync(orderNumber), Times.Once);
        }

        [TestMethod]
        public async Task DeleteOrderAsync_EmptyOrderNumber_ReturnsFalse()
        {
            // Act
            var result = await _orderService.DeleteOrderAsync("");

            // Assert
            Assert.IsFalse(result);
            _mockRepository.Verify(r => r.DeleteOrderAsync(It.IsAny<string>()), Times.Never);
        }

        [TestMethod]
        public async Task GetOrdersByCustomerAsync_ValidCustomerNumber_ReturnsCustomerOrders()
        {
            // Arrange
            var customerNumber = "737268";
            var allOrders = GetTestOrders();
            _mockRepository.Setup(r => r.GetAllOrdersAsync()).ReturnsAsync(allOrders);

            // Act
            var result = await _orderService.GetOrdersByCustomerAsync(customerNumber);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count());
            Assert.IsTrue(result.All(o => o.CustomerNumber == customerNumber));
            Assert.IsInstanceOfType(result.First(), typeof(OrderDto));
        }

        private List<Order> GetTestOrders()
        {
            return new List<Order>
            {
                new Order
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
                            Description = "Super awesome starfighter",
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
                            Description = "",
                            Price = 0.15m,
                            ProductGroup = "Normal"
                        }
                    }
                },
                new Order
                {
                    OrderNumber = "17835",
                    OrderDate = new DateTime(2014, 7, 5),
                    CustomerName = "Kalle Svensson",
                    CustomerNumber = "265849",
                    OrderLines = new List<OrderLine>
                    {
                        new OrderLine
                        {
                            OrderNumber = "17835",
                            OrderLineNumber = 1,
                            ProductNumber = "123-100",
                            Quantity = 75,
                            Name = "Little Guys",
                            Description = "Small Guys",
                            Price = 0.99m,
                            ProductGroup = "Normal"
                        }
                    }
                }
            };
        }
    }
}
