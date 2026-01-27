using CentiroHomeAssignment.Application.DataLoaders;
using CentiroHomeAssignment.Domain.Entities;
using CentiroHomeAssignment.Infrastructure.DataLoaders.Mapping;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CentiroHomeAssignment.Infrastructure.DataLoaders
{
    /// <summary>
    /// Professional data loader implementation using CsvHelper library
    /// for reading orders from pipe-separated CSV files
    /// </summary>
    public class CsvDataLoader : IDataLoader
    {
        private readonly string _dataPath;
        private readonly ILogger<CsvDataLoader> _logger;
        private readonly CsvConfiguration _csvConfiguration;

        public CsvDataLoader(IHostEnvironment environment, ILogger<CsvDataLoader> logger)
        {
            _dataPath = Path.Combine(environment.ContentRootPath, "App_Data");
            _logger = logger;

            // Configure CsvHelper for pipe-delimited format
            _csvConfiguration = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = "|",
                HasHeaderRecord = true,
                TrimOptions = TrimOptions.Trim,
                BadDataFound = context =>
                {
                    _logger.LogWarning($"Bad data found: {context.RawRecord}");
                },
                MissingFieldFound = null, // Don't throw on missing fields
                HeaderValidated = null, // Don't validate headers
                IgnoreBlankLines = true
            };
        }

        public async Task<IEnumerable<Order>> LoadOrdersAsync()
        {
            return await Task.Run(() => LoadOrders());
        }

        private List<Order> LoadOrders()
        {
            var orders = new Dictionary<string, Order>();

            if (!Directory.Exists(_dataPath))
            {
                _logger.LogWarning($"Data directory not found: {_dataPath}");
                return new List<Order>();
            }

            var csvFiles = Directory.GetFiles(_dataPath, "*.txt");
            _logger.LogInformation($"Found {csvFiles.Length} CSV files to process");

            foreach (var file in csvFiles)
            {
                try
                {
                    _logger.LogInformation($"Processing file: {Path.GetFileName(file)}");
                    ProcessCsvFile(file, orders);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error processing file {file}");
                }
            }

            _logger.LogInformation($"Loaded {orders.Count} orders with {orders.Sum(o => o.Value.OrderLines.Count)} order lines");
            return orders.Values.ToList();
        }

        private void ProcessCsvFile(string filePath, Dictionary<string, Order> orders)
        {
            try
            {
                using var reader = new StreamReader(filePath);
                using var csv = new CsvReader(reader, _csvConfiguration);

                csv.Context.RegisterClassMap<OrderLineCsvMap>();

                var orderLines = csv.GetRecords<OrderLine>().ToList();

                if (orderLines.Count == 0)
                {
                    _logger.LogWarning($"File {filePath} contains no valid data rows");
                    return;
                }

                // Group order lines by order number
                foreach (var orderLine in orderLines)
                {
                    if (!ValidateOrderLine(orderLine, filePath))
                        continue;

                    // Create order if it doesn't exist
                    if (!orders.ContainsKey(orderLine.OrderNumber))
                    {
                        orders[orderLine.OrderNumber] = CreateOrderFromLine(orderLine);
                    }

                    // Add order line to the order
                    orders[orderLine.OrderNumber].OrderLines.Add(orderLine);
                }
            }
            catch (CsvHelperException ex)
            {
                _logger.LogError(ex, $"CSV parsing error in file {filePath}");
                throw new InvalidDataException($"Failed to parse CSV file: {filePath}", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Unexpected error processing file {filePath}");
                throw;
            }
        }

        private bool ValidateOrderLine(OrderLine orderLine, string filePath)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(orderLine.OrderNumber))
                errors.Add("OrderNumber is required");

            if (orderLine.OrderLineNumber <= 0)
                errors.Add("OrderLineNumber must be positive");

            if (string.IsNullOrWhiteSpace(orderLine.ProductNumber))
                errors.Add("ProductNumber is required");

            if (orderLine.Quantity <= 0)
                errors.Add("Quantity must be positive");

            if (string.IsNullOrWhiteSpace(orderLine.Name))
                errors.Add("Product Name is required");

            if (orderLine.Price < 0)
                errors.Add("Price cannot be negative");

            if (orderLine.OrderDate == DateTime.MinValue)
                errors.Add("OrderDate is required");

            if (string.IsNullOrWhiteSpace(orderLine.CustomerName))
                errors.Add("CustomerName is required");

            if (string.IsNullOrWhiteSpace(orderLine.CustomerNumber))
                errors.Add("CustomerNumber is required");

            if (errors.Any())
            {
                _logger.LogWarning($"Invalid order line in {filePath} for order {orderLine.OrderNumber}: {string.Join(", ", errors)}");
                return false;
            }

            return true;
        }

        private Order CreateOrderFromLine(OrderLine orderLine)
        {
            return new Order
            {
                OrderNumber = orderLine.OrderNumber,
                OrderDate = orderLine.OrderDate,
                CustomerName = orderLine.CustomerName,
                CustomerNumber = orderLine.CustomerNumber,
                OrderLines = new List<OrderLine>()
            };
        }
    }
}
