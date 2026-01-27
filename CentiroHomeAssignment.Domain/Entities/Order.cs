using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace CentiroHomeAssignment.Domain.Entities
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string OrderNumber { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; }

        [Required]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        public string CustomerNumber { get; set; } = string.Empty;

        public virtual ICollection<OrderLine> OrderLines { get; set; }

        public Order()
        {
            OrderLines = new List<OrderLine>();
        }

        public decimal TotalAmount => OrderLines?.Sum(ol => ol.TotalPrice) ?? 0;
        public int TotalItems => OrderLines?.Sum(ol => ol.Quantity) ?? 0;
    }
}
