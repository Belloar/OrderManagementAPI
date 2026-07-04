using OrderManagementAPI.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagementAPI.Entities
{
    public class Order : BaseEntity
    {
        public Customer Customer { get; set; }
        public Guid CustomerId { get; set; }
        public OrderStatus OrderStatus { get; set; } = OrderStatus.Initiated;
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.NotPaid;
        public DateTime OrderedOn { get; set; }
        public DateTime DeliveredOn { get; set; }
        public ICollection<OrderItem> Items { get; set; } = [];
        public Double Price { get; set; }
    }
}
