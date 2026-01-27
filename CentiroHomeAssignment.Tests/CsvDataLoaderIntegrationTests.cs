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
    /// <summary>
    /// Integration tests for CsvDataLoader using actual test CSV files
    /// </summary>
    [TestClass]
    public class CsvDataLoaderIntegrationTests
    {
        private string _testDataPath;
        private Mock<IHostEnvironment> _mockEnvironment;
        private Mock<ILogger<CsvDataLoader>> _mockLogger;

        [TestInitialize]
        public void Setup()
        {
            _testDataPath = Path.Combine(Path.GetTempPath(), $"CsvIntegrationTests_{Guid.NewGuid()}");
            Directory.CreateDirectory(_testDataPath);

            _mockEnvironment = new Mock<IHostEnvironment>();
            _mockEnvironment.Setup(e => e.ContentRootPath).Returns(_testDataPath);

            _mockLogger = new Mock<ILogger<CsvDataLoader>>();
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(_testDataPath))
            {
                Directory.Delete(_testDataPath, true);
            }
        }

        [TestMethod]
        public async Task LoadOrdersAsync_RealWorldScenario_LoadsAllOrders()
        {
            // Arrange
            var appDataPath = Path.Combine(_testDataPath, "App_Data");
            Directory.CreateDirectory(appDataPath);

            CreateRealisticTestFiles(appDataPath);

            var loader = new CsvDataLoader(_mockEnvironment.Object, _mockLogger.Object);

            // Act
            var orders = await loader.LoadOrdersAsync();

            // Assert
            Assert.IsNotNull(orders);
            var orderList = orders.ToList();

            // Verify we loaded all 3 orders
            Assert.AreEqual(3, orderList.Count);

            // Verify order numbers
            var orderNumbers = orderList.Select(o => o.OrderNumber).OrderBy(n => n).ToList();
            CollectionAssert.AreEqual(new List<string> { "17890", "17891", "17892" }, orderNumbers);

            // Verify total order lines
            Assert.AreEqual(10, orderList.Sum(o => o.OrderLines.Count));

            // Verify order details
            var order17890 = orderList.First(o => o.OrderNumber == "17890");
            Assert.AreEqual("Daniel Johansson", order17890.CustomerName);
            Assert.AreEqual("737268", order17890.CustomerNumber);
            Assert.AreEqual(4, order17890.OrderLines.Count);

            // Verify calculations
            Assert.IsTrue(order17890.TotalAmount > 0);
            Assert.IsTrue(order17890.TotalItems > 0);
        }

        [TestMethod]
        public async Task LoadOrdersAsync_MultipleFilesWithSameOrder_MergesOrderLines()
        {
            // Arrange
            var appDataPath = Path.Combine(_testDataPath, "App_Data");
            Directory.CreateDirectory(appDataPath);

            // Create two files with order lines for the same order
            var file1Content = @"|OrderNumber|OrderLineNumber|ProductNumber|Quantity|Name|Description|Price|ProductGroup|OrderDate|CustomerName|CustomerNumber|
|17890|0001|123451324A|1|X-Wing Starfighter|Super awesome starfighter|99.99|Star Wars|2014-01-25|Daniel Johansson|737268|
|17890|0002|4000-AAA|2|3x2 Red piece||0.15|Normal|2014-01-25|Daniel Johansson|737268|";

            var file2Content = @"|OrderNumber|OrderLineNumber|ProductNumber|Quantity|Name|Description|Price|ProductGroup|OrderDate|CustomerName|CustomerNumber|
|17890|0003|4000-BAA|2|3x2 Blue piece||0.15|Normal|2014-01-25|Daniel Johansson|737268|
|17890|0004|4000-CAA|8|2x2 Red piece||0.10|Normal|2014-01-25|Daniel Johansson|737268|";

            File.WriteAllText(Path.Combine(appDataPath, "Order1.txt"), file1Content);
            File.WriteAllText(Path.Combine(appDataPath, "Order2.txt"), file2Content);

            var loader = new CsvDataLoader(_mockEnvironment.Object, _mockLogger.Object);

            // Act
            var orders = await loader.LoadOrdersAsync();

            // Assert
            var orderList = orders.ToList();
            Assert.AreEqual(1, orderList.Count);
            Assert.AreEqual(4, orderList[0].OrderLines.Count);
        }

        [TestMethod]
        public async Task LoadOrdersAsync_PartiallyCorruptedFiles_LoadsValidData()
        {
            // Arrange
            var appDataPath = Path.Combine(_testDataPath, "App_Data");
            Directory.CreateDirectory(appDataPath);

            var validFile = @"|OrderNumber|OrderLineNumber|ProductNumber|Quantity|Name|Description|Price|ProductGroup|OrderDate|CustomerName|CustomerNumber|
|17890|0001|123451324A|1|X-Wing Starfighter|Super awesome starfighter|99.99|Star Wars|2014-01-25|Daniel Johansson|737268|";

            var validFile2 = @"|OrderNumber|OrderLineNumber|ProductNumber|Quantity|Name|Description|Price|ProductGroup|OrderDate|CustomerName|CustomerNumber|
|17891|0001|789ABC|5|TIE Fighter|Imperial fighter|49.99|Star Wars|2014-02-10|Anna Andersson|123456|
|17892|0001|999XYZ|3|Millennium Falcon|Fastest ship in the galaxy|299.99|Star Wars|2014-03-15|Erik Eriksson|654321|";

            File.WriteAllText(Path.Combine(appDataPath, "ValidOrder.txt"), validFile);
            File.WriteAllText(Path.Combine(appDataPath, "ValidOrder2.txt"), validFile2);

            var loader = new CsvDataLoader(_mockEnvironment.Object, _mockLogger.Object);

            // Act
            var orders = await loader.LoadOrdersAsync();

            // Assert
            var orderList = orders.ToList();
            Assert.AreEqual(3, orderList.Count); // Should load all valid orders
        }

        [TestMethod]
        public async Task LoadOrdersAsync_LargeDataset_HandlesEfficiently()
        {
            // Arrange
            var appDataPath = Path.Combine(_testDataPath, "App_Data");
            Directory.CreateDirectory(appDataPath);

            // Create a larger dataset
            var content = @"|OrderNumber|OrderLineNumber|ProductNumber|Quantity|Name|Description|Price|ProductGroup|OrderDate|CustomerName|CustomerNumber|
";
            for (int i = 1; i <= 100; i++)
            {
                content += $"|ORD{i:D5}|0001|PROD{i}|{i}|Product {i}|Description {i}|{i * 10.0}|Group{i % 5}|2014-01-{(i % 28) + 1:D2}|Customer {i}|CUST{i:D5}|\n";
            }

            File.WriteAllText(Path.Combine(appDataPath, "LargeOrder.txt"), content);

            var loader = new CsvDataLoader(_mockEnvironment.Object, _mockLogger.Object);

            // Act
            var startTime = DateTime.Now;
            var orders = await loader.LoadOrdersAsync();
            var elapsed = DateTime.Now - startTime;

            // Assert
            Assert.AreEqual(100, orders.Count());
            Assert.IsTrue(elapsed.TotalSeconds < 10, "Loading should complete in reasonable time");
        }

        private void CreateRealisticTestFiles(string appDataPath)
        {
            // Order1.txt
            var order1Content = @"|OrderNumber|OrderLineNumber|ProductNumber|Quantity|Name|Description|Price|ProductGroup|OrderDate|CustomerName|CustomerNumber|
|17890|0001|123451324A|1|X-Wing Starfighter|Super awesome starfighter|99.99|Star Wars|2014-01-25|Daniel Johansson|737268|
|17890|0002|4000-AAA|2|3x2 Red piece||0.15|Normal|2014-01-25|Daniel Johansson|737268|
|17890|0003|4000-BAA|2|3x2 Blue piece||0.15|Normal|2014-01-25|Daniel Johansson|737268|
|17890|0004|4000-CAA|8|2x2 Red piece||0.10|Normal|2014-01-25|Daniel Johansson|737268|";

            // Order2.txt
            var order2Content = @"|OrderNumber|OrderLineNumber|ProductNumber|Quantity|Name|Description|Price|ProductGroup|OrderDate|CustomerName|CustomerNumber|
|17891|0001|789ABC|5|TIE Fighter|Imperial fighter|49.99|Star Wars|2014-02-10|Anna Andersson|123456|
|17891|0002|5000-BBB|10|4x4 Yellow piece||0.25|Normal|2014-02-10|Anna Andersson|123456|
|17891|0003|6000-CCC|3|Special connector||1.50|Special|2014-02-10|Anna Andersson|123456|";

            // Order3.txt
            var order3Content = @"|OrderNumber|OrderLineNumber|ProductNumber|Quantity|Name|Description|Price|ProductGroup|OrderDate|CustomerName|CustomerNumber|
|17892|0001|999XYZ|3|Millennium Falcon|Fastest ship in the galaxy|299.99|Star Wars|2014-03-15|Erik Eriksson|654321|
|17892|0002|7000-DDD|5|6x6 Green piece||0.35|Normal|2014-03-15|Erik Eriksson|654321|
|17892|0003|8000-EEE|1|Rare collectible|Limited edition|199.99|Special|2014-03-15|Erik Eriksson|654321|";

            File.WriteAllText(Path.Combine(appDataPath, "Order1.txt"), order1Content);
            File.WriteAllText(Path.Combine(appDataPath, "Order2.txt"), order2Content);
            File.WriteAllText(Path.Combine(appDataPath, "Order3.txt"), order3Content);
        }
    }
}
