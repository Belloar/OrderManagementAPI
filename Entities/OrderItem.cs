using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagementAPI.Entities
{
    public class OrderItem : BaseEntity
    {
        public Guid OrderId { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public Double UnitPrice { get; set; } 
    }
}
