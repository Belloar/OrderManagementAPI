using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagementAPI.Entities
{
    public class Customer : BaseEntity
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public ICollection<Order> Orders { get; set; } = [];
    }
}
