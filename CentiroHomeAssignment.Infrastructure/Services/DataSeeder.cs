using CentiroHomeAssignment.Application.DataLoaders;
using CentiroHomeAssignment.Infrastructure.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CentiroHomeAssignment.Infrastructure.Services
{
    /// <summary>
    /// Service responsible for seeding the in-memory database with data from external sources
    /// </summary>
    public class DataSeeder
    {
        private readonly OrderDbContext _context;
        private readonly IDataLoader _dataLoader;
        private readonly ILogger<DataSeeder> _logger;

        public DataSeeder(OrderDbContext context, IDataLoader dataLoader, ILogger<DataSeeder> logger)
        {
            _context = context;
            _dataLoader = dataLoader;
            _logger = logger;
        }

        /// <summary>
        /// Seeds the database with orders from the configured data loader
        /// </summary>
        public async Task SeedAsync()
        {
            try
            {
                // Check if database is already seeded
                if (_context.Orders.Any())
                {
                    _logger.LogInformation("Database already contains data. Skipping seed.");
                    return;
                }

                _logger.LogInformation("Starting database seeding...");

                // Load orders from data source
                var orders = await _dataLoader.LoadOrdersAsync();

                if (orders == null || !orders.Any())
                {
                    _logger.LogWarning("No orders loaded from data source");
                    return;
                }

                // Add orders to database
                foreach (var order in orders)
                {
                    _context.Orders.Add(order);
                }

                await _context.SaveChangesAsync();

                var orderCount = orders.Count();
                var orderLineCount = orders.Sum(o => o.OrderLines.Count);
                _logger.LogInformation($"Database seeding completed. Added {orderCount} orders with {orderLineCount} order lines.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while seeding database");
                throw;
            }
        }
    }
}
