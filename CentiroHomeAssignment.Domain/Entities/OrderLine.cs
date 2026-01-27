using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CentiroHomeAssignment.Domain.Entities
{
    public class OrderLine
    {
        [Key]
        public int Id { get; set; }

        public int OrderId { get; set; }

        [Required]
        public string OrderNumber { get; set; } = string.Empty;

        [Required]
        public int OrderLineNumber { get; set; }

        [Required]
        public string ProductNumber { get; set; } = string.Empty;

        public int Quantity { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string ProductGroup { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerNumber { get; set; } = string.Empty;

        [ForeignKey("OrderId")]
        public virtual Order? Order { get; set; }

        [NotMapped]
        public decimal TotalPrice => Quantity * Price;
    }
}
