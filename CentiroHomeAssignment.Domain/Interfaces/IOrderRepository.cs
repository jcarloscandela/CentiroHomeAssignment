using CentiroHomeAssignment.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CentiroHomeAssignment.Domain.Interfaces
{
    /// <summary>
    /// Repository interface for order data access.
    /// </summary>
    public interface IOrderRepository
    {
        /// <summary>
        /// Gets all orders from the data source
        /// </summary>
        Task<IEnumerable<Order>> GetAllOrdersAsync();

        /// <summary>
        /// Gets a specific order by order number
        /// </summary>
        Task<Order?> GetOrderByNumberAsync(string orderNumber);

        /// <summary>
        /// Adds a new order to the data source
        /// </summary>
        Task<bool> AddOrderAsync(Order order);

        /// <summary>
        /// Updates an existing order
        /// </summary>
        Task<bool> UpdateOrderAsync(Order order);

        /// <summary>
        /// Deletes an order by order number
        /// </summary>
        Task<bool> DeleteOrderAsync(string orderNumber);
    }
}
