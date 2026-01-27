using CentiroHomeAssignment.Application.DTOs;
using CentiroHomeAssignment.Application.Validation;
using CentiroHomeAssignment.Domain.Entities;
using CentiroHomeAssignment.Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CentiroHomeAssignment.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderValidator _orderValidator;

        public OrderService(IOrderRepository orderRepository, IOrderValidator orderValidator)
        {
            _orderRepository = orderRepository;
            _orderValidator = orderValidator;
        }

        public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
        {
            var orders = await _orderRepository.GetAllOrdersAsync();
            return orders.Select(MapToDto).ToList();
        }

        public async Task<OrderDto?> GetOrderByNumberAsync(string orderNumber)
        {
            if (string.IsNullOrWhiteSpace(orderNumber))
                return null;

            var order = await _orderRepository.GetOrderByNumberAsync(orderNumber);
            return order != null ? MapToDto(order) : null;
        }

        public async Task<OrderDto?> CreateOrderAsync(CreateOrderDto createOrderDto)
        {
            var order = MapToEntity(createOrderDto);

            var validationResult = _orderValidator.ValidateOrder(order);
            if (!validationResult.IsValid)
                return null;

            var existingOrder = await _orderRepository.GetOrderByNumberAsync(order.OrderNumber);
            if (existingOrder != null)
                return null;

            var success = await _orderRepository.AddOrderAsync(order);
            if (!success)
                return null;

            var createdOrder = await _orderRepository.GetOrderByNumberAsync(order.OrderNumber);
            return createdOrder != null ? MapToDto(createdOrder) : null;
        }

        public async Task<bool> UpdateOrderAsync(string orderNumber, CreateOrderDto updateOrderDto)
        {
            if (orderNumber != updateOrderDto.OrderNumber)
                return false;

            var order = MapToEntity(updateOrderDto);

            var validationResult = _orderValidator.ValidateOrder(order);
            if (!validationResult.IsValid)
                return false;

            var existingOrder = await _orderRepository.GetOrderByNumberAsync(orderNumber);
            if (existingOrder == null)
                return false;

            // Preserve the Id from the existing order
            order.Id = existingOrder.Id;

            return await _orderRepository.UpdateOrderAsync(order);
        }

        public async Task<bool> DeleteOrderAsync(string orderNumber)
        {
            if (string.IsNullOrWhiteSpace(orderNumber))
                return false;

            return await _orderRepository.DeleteOrderAsync(orderNumber);
        }

        public async Task<IEnumerable<OrderDto>> GetOrdersByCustomerAsync(string customerNumber)
        {
            if (string.IsNullOrWhiteSpace(customerNumber))
                return Enumerable.Empty<OrderDto>();

            var allOrders = await _orderRepository.GetAllOrdersAsync();
            var customerOrders = allOrders.Where(o => o.CustomerNumber == customerNumber).ToList();
            return customerOrders.Select(MapToDto).ToList();
        }

        #region Mapping Methods

        private static OrderDto MapToDto(Order order)
        {
            return new OrderDto
            {
                OrderNumber = order.OrderNumber,
                OrderDate = order.OrderDate,
                CustomerName = order.CustomerName,
                CustomerNumber = order.CustomerNumber,
                TotalAmount = order.TotalAmount,
                TotalItems = order.TotalItems,
                OrderLines = order.OrderLines?.Select(ol => new OrderLineDto
                {
                    OrderLineNumber = ol.OrderLineNumber,
                    ProductNumber = ol.ProductNumber,
                    Quantity = ol.Quantity,
                    Name = ol.Name,
                    Description = ol.Description,
                    Price = ol.Price,
                    ProductGroup = ol.ProductGroup,
                    TotalPrice = ol.TotalPrice
                }).ToList() ?? new List<OrderLineDto>()
            };
        }

        private static Order MapToEntity(CreateOrderDto dto)
        {
            var order = new Order
            {
                OrderNumber = dto.OrderNumber,
                OrderDate = dto.OrderDate,
                CustomerName = dto.CustomerName,
                CustomerNumber = dto.CustomerNumber,
                OrderLines = new List<OrderLine>()
            };

            foreach (var lineDto in dto.OrderLines)
            {
                order.OrderLines.Add(new OrderLine
                {
                    OrderNumber = dto.OrderNumber,
                    OrderLineNumber = lineDto.OrderLineNumber,
                    ProductNumber = lineDto.ProductNumber,
                    Quantity = lineDto.Quantity,
                    Name = lineDto.Name,
                    Description = lineDto.Description,
                    Price = lineDto.Price,
                    ProductGroup = lineDto.ProductGroup,
                    OrderDate = dto.OrderDate,
                    CustomerName = dto.CustomerName,
                    CustomerNumber = dto.CustomerNumber
                });
            }

            return order;
        }

        #endregion
    }
}
