using CentiroHomeAssignment.Domain.Entities;
using CsvHelper.Configuration;
using System.Globalization;

namespace CentiroHomeAssignment.Infrastructure.DataLoaders.Mapping
{
    /// <summary>
    /// CsvHelper mapping class for OrderLine records from pipe-delimited CSV files
    /// </summary>
    public sealed class OrderLineCsvMap : ClassMap<OrderLine>
    {
        public OrderLineCsvMap()
        {
            Map(m => m.OrderNumber).Name("OrderNumber").Index(0);
            Map(m => m.OrderLineNumber).Name("OrderLineNumber").Index(1);
            Map(m => m.ProductNumber).Name("ProductNumber").Index(2);
            Map(m => m.Quantity).Name("Quantity").Index(3);
            Map(m => m.Name).Name("Name").Index(4);
            Map(m => m.Description).Name("Description").Index(5);
            Map(m => m.Price).Name("Price").Index(6)
                .TypeConverterOption.CultureInfo(CultureInfo.InvariantCulture);
            Map(m => m.ProductGroup).Name("ProductGroup").Index(7);
            Map(m => m.OrderDate).Name("OrderDate").Index(8)
                .TypeConverterOption.Format("yyyy-MM-dd");
            Map(m => m.CustomerName).Name("CustomerName").Index(9);
            Map(m => m.CustomerNumber).Name("CustomerNumber").Index(10);
        }
    }
}
