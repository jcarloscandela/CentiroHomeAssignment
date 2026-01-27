namespace CentiroHomeAssignment.Application.DTOs
{
    public class OrderDto
    {
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerNumber { get; set; } = string.Empty;
        public List<OrderLineDto> OrderLines { get; set; } = new();
        public decimal TotalAmount { get; set; }
        public int TotalItems { get; set; }
    }

    public class OrderLineDto
    {
        public int OrderLineNumber { get; set; }
        public string ProductNumber { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ProductGroup { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }
    }

    public class CreateOrderDto
    {
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerNumber { get; set; } = string.Empty;
        public List<CreateOrderLineDto> OrderLines { get; set; } = new();
    }

    public class CreateOrderLineDto
    {
        public int OrderLineNumber { get; set; }
        public string ProductNumber { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ProductGroup { get; set; } = string.Empty;
    }
}
