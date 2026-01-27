using CentiroHomeAssignment.Application.DataLoaders;
using CentiroHomeAssignment.Infrastructure.DataLoaders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CentiroHomeAssignment.Tests
{
    [TestClass]
    public class CsvDataLoaderTests
    {
        private Mock<IHostEnvironment> _mockEnvironment;
        private Mock<ILogger<CsvDataLoader>> _mockLogger;
        private string _testDataPath;

        [TestInitialize]
        public void Setup()
        {
            _mockEnvironment = new Mock<IHostEnvironment>();
            _mockLogger = new Mock<ILogger<CsvDataLoader>>();

            // Create a temporary directory for test data
            _testDataPath = Path.Combine(Path.GetTempPath(), $"CsvDataLoaderTests_{Guid.NewGuid()}");
            Directory.CreateDirectory(_testDataPath);

            _mockEnvironment.Setup(e => e.ContentRootPath).Returns(_testDataPath);
        }

        [TestCleanup]
        public void Cleanup()
        {
            // Clean up test directory
            if (Directory.Exists(_testDataPath))
            {
                Directory.Delete(_testDataPath, true);
            }
        }

        [TestMethod]
        public async Task LoadOrdersAsync_ValidCsvFile_ReturnsOrders()
        {
            // Arrange
            var appDataPath = Path.Combine(_testDataPath, "App_Data");
            Directory.CreateDirectory(appDataPath);

            var csvContent = @"|OrderNumber|OrderLineNumber|ProductNumber|Quantity|Name|Description|Price|ProductGroup|OrderDate|CustomerName|CustomerNumber|
|17890|0001|123451324A|1|X-Wing Starfighter|Super awesome starfighter|99.99|Star Wars|2014-01-25|Daniel Johansson|737268|
|17890|0002|4000-AAA|2|3x2 Red piece||0.15|Normal|2014-01-25|Daniel Johansson|737268|
|17891|0001|789ABC|5|TIE Fighter|Imperial fighter|49.99|Star Wars|2014-02-10|Anna Andersson|123456|";

            File.WriteAllText(Path.Combine(appDataPath, "TestOrder.txt"), csvContent);

            var loader = new CsvDataLoader(_mockEnvironment.Object, _mockLogger.Object);

            // Act
            var orders = await loader.LoadOrdersAsync();

            // Assert
            Assert.IsNotNull(orders);
            var orderList = orders.ToList();
            Assert.AreEqual(2, orderList.Count);

            var firstOrder = orderList.FirstOrDefault(o => o.OrderNumber == "17890");
            Assert.IsNotNull(firstOrder);
            Assert.AreEqual("Daniel Johansson", firstOrder.CustomerName);
            Assert.AreEqual("737268", firstOrder.CustomerNumber);
            Assert.AreEqual(2, firstOrder.OrderLines.Count);
            Assert.AreEqual(100.29m, firstOrder.TotalAmount); // 99.99 + (2 * 0.15)
        }

        [TestMethod]
        public async Task LoadOrdersAsync_MultipleFiles_CombinesOrders()
        {
            // Arrange
            var appDataPath = Path.Combine(_testDataPath, "App_Data");
            Directory.CreateDirectory(appDataPath);

            var csv1 = @"|OrderNumber|OrderLineNumber|ProductNumber|Quantity|Name|Description|Price|ProductGroup|OrderDate|CustomerName|CustomerNumber|
|17890|0001|123451324A|1|X-Wing Starfighter|Super awesome starfighter|99.99|Star Wars|2014-01-25|Daniel Johansson|737268|";

            var csv2 = @"|OrderNumber|OrderLineNumber|ProductNumber|Quantity|Name|Description|Price|ProductGroup|OrderDate|CustomerName|CustomerNumber|
|17890|0002|4000-AAA|2|3x2 Red piece||0.15|Normal|2014-01-25|Daniel Johansson|737268|";

            File.WriteAllText(Path.Combine(appDataPath, "Order1.txt"), csv1);
            File.WriteAllText(Path.Combine(appDataPath, "Order2.txt"), csv2);

            var loader = new CsvDataLoader(_mockEnvironment.Object, _mockLogger.Object);

            // Act
            var orders = await loader.LoadOrdersAsync();

            // Assert
            var orderList = orders.ToList();
            Assert.AreEqual(1, orderList.Count);
            Assert.AreEqual(2, orderList[0].OrderLines.Count);
        }

        [TestMethod]
        public async Task LoadOrdersAsync_EmptyDirectory_ReturnsEmptyList()
        {
            // Arrange
            var appDataPath = Path.Combine(_testDataPath, "App_Data");
            Directory.CreateDirectory(appDataPath);

            var loader = new CsvDataLoader(_mockEnvironment.Object, _mockLogger.Object);

            // Act
            var orders = await loader.LoadOrdersAsync();

            // Assert
            Assert.IsNotNull(orders);
            Assert.AreEqual(0, orders.Count());
        }

        [TestMethod]
        public async Task LoadOrdersAsync_DirectoryNotFound_ReturnsEmptyList()
        {
            // Arrange
            var loader = new CsvDataLoader(_mockEnvironment.Object, _mockLogger.Object);

            // Act
            var orders = await loader.LoadOrdersAsync();

            // Assert
            Assert.IsNotNull(orders);
            Assert.AreEqual(0, orders.Count());
        }

        [TestMethod]
        public async Task LoadOrdersAsync_InvalidData_SkipsInvalidLines()
        {
            // Arrange
            var appDataPath = Path.Combine(_testDataPath, "App_Data");
            Directory.CreateDirectory(appDataPath);

            var csvContent = @"|OrderNumber|OrderLineNumber|ProductNumber|Quantity|Name|Description|Price|ProductGroup|OrderDate|CustomerName|CustomerNumber|
|17890|0001|123451324A|1|X-Wing Starfighter|Super awesome starfighter|99.99|Star Wars|2014-01-25|Daniel Johansson|737268|
||0002|4000-AAA|2|3x2 Red piece||0.15|Normal|2014-01-25|Daniel Johansson|737268|
|17891|0001|789ABC|5|TIE Fighter|Imperial fighter|49.99|Star Wars|2014-02-10|Anna Andersson|123456|";

            File.WriteAllText(Path.Combine(appDataPath, "TestOrder.txt"), csvContent);

            var loader = new CsvDataLoader(_mockEnvironment.Object, _mockLogger.Object);

            // Act
            var orders = await loader.LoadOrdersAsync();

            // Assert
            Assert.IsNotNull(orders);
            var orderList = orders.ToList();
            Assert.AreEqual(2, orderList.Count); // Invalid line should be skipped
        }

        [TestMethod]
        public async Task LoadOrdersAsync_BlankLines_IgnoresBlankLines()
        {
            // Arrange
            var appDataPath = Path.Combine(_testDataPath, "App_Data");
            Directory.CreateDirectory(appDataPath);

            var csvContent = @"|OrderNumber|OrderLineNumber|ProductNumber|Quantity|Name|Description|Price|ProductGroup|OrderDate|CustomerName|CustomerNumber|
|17890|0001|123451324A|1|X-Wing Starfighter|Super awesome starfighter|99.99|Star Wars|2014-01-25|Daniel Johansson|737268|

|17890|0002|4000-AAA|2|3x2 Red piece||0.15|Normal|2014-01-25|Daniel Johansson|737268|";

            File.WriteAllText(Path.Combine(appDataPath, "TestOrder.txt"), csvContent);

            var loader = new CsvDataLoader(_mockEnvironment.Object, _mockLogger.Object);

            // Act
            var orders = await loader.LoadOrdersAsync();

            // Assert
            var orderList = orders.ToList();
            Assert.AreEqual(1, orderList.Count);
            Assert.AreEqual(2, orderList[0].OrderLines.Count);
        }

        [TestMethod]
        public async Task LoadOrdersAsync_NegativeQuantity_SkipsInvalidLine()
        {
            // Arrange
            var appDataPath = Path.Combine(_testDataPath, "App_Data");
            Directory.CreateDirectory(appDataPath);

            var csvContent = @"|OrderNumber|OrderLineNumber|ProductNumber|Quantity|Name|Description|Price|ProductGroup|OrderDate|CustomerName|CustomerNumber|
|17890|0001|123451324A|-1|X-Wing Starfighter|Super awesome starfighter|99.99|Star Wars|2014-01-25|Daniel Johansson|737268|
|17891|0001|789ABC|5|TIE Fighter|Imperial fighter|49.99|Star Wars|2014-02-10|Anna Andersson|123456|";

            File.WriteAllText(Path.Combine(appDataPath, "TestOrder.txt"), csvContent);

            var loader = new CsvDataLoader(_mockEnvironment.Object, _mockLogger.Object);

            // Act
            var orders = await loader.LoadOrdersAsync();

            // Assert
            var orderList = orders.ToList();
            Assert.AreEqual(1, orderList.Count);
            Assert.AreEqual("17891", orderList[0].OrderNumber);
        }

        [TestMethod]
        public async Task LoadOrdersAsync_MissingRequiredFields_SkipsInvalidLine()
        {
            // Arrange
            var appDataPath = Path.Combine(_testDataPath, "App_Data");
            Directory.CreateDirectory(appDataPath);

            var csvContent = @"|OrderNumber|OrderLineNumber|ProductNumber|Quantity|Name|Description|Price|ProductGroup|OrderDate|CustomerName|CustomerNumber|
|17890|0001||1|X-Wing Starfighter|Super awesome starfighter|99.99|Star Wars|2014-01-25|Daniel Johansson|737268|
|17891|0001|789ABC|5|TIE Fighter|Imperial fighter|49.99|Star Wars|2014-02-10|Anna Andersson|123456|";

            File.WriteAllText(Path.Combine(appDataPath, "TestOrder.txt"), csvContent);

            var loader = new CsvDataLoader(_mockEnvironment.Object, _mockLogger.Object);

            // Act
            var orders = await loader.LoadOrdersAsync();

            // Assert
            var orderList = orders.ToList();
            Assert.AreEqual(1, orderList.Count);
            Assert.AreEqual("17891", orderList[0].OrderNumber);
        }

        [TestMethod]
        public async Task LoadOrdersAsync_ValidatesOrderLineFields()
        {
            // Arrange
            var appDataPath = Path.Combine(_testDataPath, "App_Data");
            Directory.CreateDirectory(appDataPath);

            var csvContent = @"|OrderNumber|OrderLineNumber|ProductNumber|Quantity|Name|Description|Price|ProductGroup|OrderDate|CustomerName|CustomerNumber|
|17890|0001|123451324A|1|X-Wing Starfighter|Super awesome starfighter|99.99|Star Wars|2014-01-25|Daniel Johansson|737268|";

            File.WriteAllText(Path.Combine(appDataPath, "TestOrder.txt"), csvContent);

            var loader = new CsvDataLoader(_mockEnvironment.Object, _mockLogger.Object);

            // Act
            var orders = await loader.LoadOrdersAsync();

            // Assert
            var order = orders.First();
            var orderLine = order.OrderLines.First();

            Assert.AreEqual("17890", orderLine.OrderNumber);
            Assert.AreEqual(1, orderLine.OrderLineNumber);
            Assert.AreEqual("123451324A", orderLine.ProductNumber);
            Assert.AreEqual(1, orderLine.Quantity);
            Assert.AreEqual("X-Wing Starfighter", orderLine.Name);
            Assert.AreEqual("Super awesome starfighter", orderLine.Description);
            Assert.AreEqual(99.99m, orderLine.Price);
            Assert.AreEqual("Star Wars", orderLine.ProductGroup);
            Assert.AreEqual(new DateTime(2014, 1, 25), orderLine.OrderDate);
            Assert.AreEqual("Daniel Johansson", orderLine.CustomerName);
            Assert.AreEqual("737268", orderLine.CustomerNumber);
        }

        [TestMethod]
        public async Task LoadOrdersAsync_EmptyDescription_AllowsEmptyDescription()
        {
            // Arrange
            var appDataPath = Path.Combine(_testDataPath, "App_Data");
            Directory.CreateDirectory(appDataPath);

            var csvContent = @"|OrderNumber|OrderLineNumber|ProductNumber|Quantity|Name|Description|Price|ProductGroup|OrderDate|CustomerName|CustomerNumber|
|17890|0001|4000-AAA|2|3x2 Red piece||0.15|Normal|2014-01-25|Daniel Johansson|737268|";

            File.WriteAllText(Path.Combine(appDataPath, "TestOrder.txt"), csvContent);

            var loader = new CsvDataLoader(_mockEnvironment.Object, _mockLogger.Object);

            // Act
            var orders = await loader.LoadOrdersAsync();

            // Assert
            var orderLine = orders.First().OrderLines.First();
            Assert.AreEqual(string.Empty, orderLine.Description);
        }

        [TestMethod]
        public async Task LoadOrdersAsync_DecimalPriceWithCulture_ParsesCorrectly()
        {
            // Arrange
            var appDataPath = Path.Combine(_testDataPath, "App_Data");
            Directory.CreateDirectory(appDataPath);

            var csvContent = @"|OrderNumber|OrderLineNumber|ProductNumber|Quantity|Name|Description|Price|ProductGroup|OrderDate|CustomerName|CustomerNumber|
|17890|0001|123451324A|1|X-Wing Starfighter|Super awesome starfighter|1234.56|Star Wars|2014-01-25|Daniel Johansson|737268|";

            File.WriteAllText(Path.Combine(appDataPath, "TestOrder.txt"), csvContent);

            var loader = new CsvDataLoader(_mockEnvironment.Object, _mockLogger.Object);

            // Act
            var orders = await loader.LoadOrdersAsync();

            // Assert
            var orderLine = orders.First().OrderLines.First();
            Assert.AreEqual(1234.56m, orderLine.Price);
        }

        [TestMethod]
        public async Task LoadOrdersAsync_GroupsOrderLinesCorrectly()
        {
            // Arrange
            var appDataPath = Path.Combine(_testDataPath, "App_Data");
            Directory.CreateDirectory(appDataPath);

            var csvContent = @"|OrderNumber|OrderLineNumber|ProductNumber|Quantity|Name|Description|Price|ProductGroup|OrderDate|CustomerName|CustomerNumber|
|17890|0001|123451324A|1|X-Wing Starfighter|Super awesome starfighter|99.99|Star Wars|2014-01-25|Daniel Johansson|737268|
|17890|0002|4000-AAA|2|3x2 Red piece||0.15|Normal|2014-01-25|Daniel Johansson|737268|
|17890|0003|4000-BAA|2|3x2 Blue piece||0.15|Normal|2014-01-25|Daniel Johansson|737268|";

            File.WriteAllText(Path.Combine(appDataPath, "TestOrder.txt"), csvContent);

            var loader = new CsvDataLoader(_mockEnvironment.Object, _mockLogger.Object);

            // Act
            var orders = await loader.LoadOrdersAsync();

            // Assert
            var orderList = orders.ToList();
            Assert.AreEqual(1, orderList.Count);

            var order = orderList[0];
            Assert.AreEqual(3, order.OrderLines.Count);
            Assert.AreEqual("17890", order.OrderNumber);

            var lineNumbers = order.OrderLines.Select(ol => ol.OrderLineNumber).OrderBy(n => n).ToList();
            CollectionAssert.AreEqual(new List<int> { 1, 2, 3 }, lineNumbers);
        }
    }
}
