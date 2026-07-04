using OrderManagementAPI.DTOs;
using OrderManagementAPI.Entities;
using OrderManagementAPI.Enums;

namespace OrderManagementAPI.Services
{
    public class OrderService
    {
        public int CreateOrder(CreateOrderRequest request)
        {
            try
            {
                var validCustomer = CustomerExists(request.CustomerId);

                if (!validCustomer) { throw new Exception("invalid customer"); }

                var order = new Order();
                var cost = 0.0;
                foreach (var product in request.OrderedProducts)
                {
                    var exists = ProductExists(product.ProductId);
                    if (!exists){ throw new Exception("one or more products do not exist"); }

                    var unit = Database.Products.SingleOrDefault(p => p.Id == product.ProductId);

                    var suppliable = CanBeSupplied(unit,product.quantity);
                    if(!suppliable) { throw new Exception($"order quantity for {unit.ProductName} cannot be met"); }

                    cost += unit.Price * product.quantity;
                    var orderItem = new OrderItem()
                    {
                        OrderId = order.Id,
                        ProductId = unit.Id,
                        ProductName = unit.ProductName,
                        UnitPrice = unit.Price
                    };
                    order.Items.Add(orderItem);
                }

                order.Price = cost;
                order.OrderedOn = request.DateOrdered;

                throw new NotImplementedException();
            }
            catch (Exception ex)
            {
                 throw new Exception(ex.Message,ex.InnerException);
            }
        }

        public List<Order> GetAllOrders()
        {
            return Database.Orders
                .OrderByDescending(o => o.OrderedOn)
                .ToList();
        }
        public List<Order> GetOrderByPaymentStatus(PaymentStatus status)
        {
            return Database.Orders
                .Where(o => o.PaymentStatus == status)
                .OrderByDescending(o => o.OrderedOn)
                .ToList();
        }
        public List<Order> GetOrderByOrderStatus(OrderStatus status)
        {
            return Database.Orders
                .Where(o => o.OrderStatus == status)
                .OrderByDescending(o => o.OrderedOn)
                .ToList();
        }
        private bool ProductExists(Guid productId)
        {
            return Database.Products.Any(p => p.Id == productId);
        }

        private bool CustomerExists(Guid customerId)
        {
            return Database.Customers.Any(c => c.Id == customerId);
        }

        private bool CanBeSupplied(Product product,int quantity)
        {
            var value = product.Quantity - quantity;

            if(value > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
