using CentiroHomeAssignment.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CentiroHomeAssignment.Application.DataLoaders
{
    /// <summary>
    /// Abstraction for loading order data from various sources.
    /// This enables flexibility to load from CSV, XML, databases, APIs, etc.
    /// </summary>
    public interface IDataLoader
    {
        /// <summary>
        /// Loads orders from the data source
        /// </summary>
        /// <returns>Collection of orders with their order lines</returns>
        Task<IEnumerable<Order>> LoadOrdersAsync();
    }
}
