using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagementAPI.Entities
{
    public class Product : BaseEntity
    {
        public string ProductName { get; set; }
        public Guid CategoryId { get; set; }
        public Category Category { get; set; }
        public Double Price { get; set; } = default;
        public int Quantity { get; set; } = default;
    }
}
