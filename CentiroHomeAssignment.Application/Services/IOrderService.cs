using CentiroHomeAssignment.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CentiroHomeAssignment.Application.Services
{
    /// <summary>
    /// Service interface for order business logic.
    /// This layer sits between the controller and repository, allowing for business logic implementation
    /// </summary>
    public interface IOrderService
    {
        /// <summary>
        /// Gets all orders
        /// </summary>
        Task<IEnumerable<OrderDto>> GetAllOrdersAsync();

        /// <summary>
        /// Gets a specific order by order number
        /// </summary>
        Task<OrderDto?> GetOrderByNumberAsync(string orderNumber);

        /// <summary>
        /// Creates a new order
        /// </summary>
        Task<OrderDto?> CreateOrderAsync(CreateOrderDto createOrderDto);

        /// <summary>
        /// Updates an existing order
        /// </summary>
        Task<bool> UpdateOrderAsync(string orderNumber, CreateOrderDto updateOrderDto);

        /// <summary>
        /// Deletes an order
        /// </summary>
        Task<bool> DeleteOrderAsync(string orderNumber);

        /// <summary>
        /// Gets orders for a specific customer
        /// </summary>
        Task<IEnumerable<OrderDto>> GetOrdersByCustomerAsync(string customerNumber);
    }
}
