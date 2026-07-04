using OrderManagementAPI.Enums;

namespace OrderManagementAPI.Entities
{
    public static class Database
    {
        public static List<Product> Products { get; set; } = new() { };
        public static List<Category> Categories { get; set; } = new() { };
        public static List<User> Users { get; set; } = new() { };
        public static List<Order> Orders { get; set; } = new() { };
        public static List<Role> Roles { get; set; } = new() { };
        public static List<Admin> Admins { get; set; } = new() { };
        public static List<Customer> Customers { get; set; } = new() { };
        public static List<UserRole> UserRoles { get; set; } = new() { };

        public static void Seed()
        {
            // ----- Roles -----
            var adminRole = new Role { RoleName = "Admin" };
            var customerRole = new Role { RoleName = "Customer" };

            Roles.AddRange(new[] { adminRole, customerRole });

            // ----- Categories -----
            var electronics = new Category { CategoryName = "Electronics" };
            var books = new Category { CategoryName = "Books" };
            var groceries = new Category { CategoryName = "Groceries" };

            Categories.AddRange(new[] { electronics, books, groceries });

            // ----- Products -----
            var laptop = new Product
            {
                ProductName = "Laptop",
                CategoryId = electronics.Id,
                Category = electronics,
                Price = 1200.00
            };

            var headphones = new Product
            {
                ProductName = "Wireless Headphones",
                CategoryId = electronics.Id,
                Category = electronics,
                Price = 150.00
            };

            var novel = new Product
            {
                ProductName = "The Great Gatsby",
                CategoryId = books.Id,
                Category = books,
                Price = 12.50
            };

            var cookbook = new Product
            {
                ProductName = "The Joy of Cooking",
                CategoryId = books.Id,
                Category = books,
                Price = 25.00
            };

            var rice = new Product
            {
                ProductName = "Rice (5kg)",
                CategoryId = groceries.Id,
                Category = groceries,
                Price = 8.75
            };

            Products.AddRange(new[] { laptop, headphones, novel, cookbook, rice });

            electronics.Products.Add(laptop);
            electronics.Products.Add(headphones);
            books.Products.Add(novel);
            books.Products.Add(cookbook);
            groceries.Products.Add(rice);

            // ----- Customers -----
            var customer1 = new Customer
            {
                FullName = "Abdur-rahman Yusuf",
                Email = "abdurrahman@example.com",
                Address = "12 Marina Street, Lagos, Nigeria"
            };

            var customer2 = new Customer
            {
                FullName = "Jane Doe",
                Email = "jane.doe@example.com",
                Address = "45 Allen Avenue, Lagos, Nigeria"
            };

            Customers.AddRange(new[] { customer1, customer2 });

            // ----- Admins -----
            var admin1 = new Admin
            {
                FullName = "Site Administrator",
                Email = "admin@example.com",
                Roles = new List<UserRole>()
            };

            Admins.Add(admin1);

            // ----- Users -----
            var adminUser = new User
            {
                Email = "admin@example.com",
                Password = "Admin@123" // NOTE: hash this in a real app
            };

            var customerUser1 = new User
            {
                Email = "abdurrahman@example.com",
                Password = "Customer@123"
            };

            var customerUser2 = new User
            {
                Email = "jane.doe@example.com",
                Password = "Customer@456"
            };

            Users.AddRange(new[] { adminUser, customerUser1, customerUser2 });

            // ----- UserRoles (linking Users <-> Roles) -----
            var adminUserRole = new UserRole
            {
                User = adminUser,
                UserId = adminUser.Id,
                Role = adminRole,
                RoleId = adminRole.Id
            };

            var customerUserRole1 = new UserRole
            {
                User = customerUser1,
                UserId = customerUser1.Id,
                Role = customerRole,
                RoleId = customerRole.Id
            };

            var customerUserRole2 = new UserRole
            {
                User = customerUser2,
                UserId = customerUser2.Id,
                Role = customerRole,
                RoleId = customerRole.Id
            };

            UserRoles.AddRange(new[] { adminUserRole, customerUserRole1, customerUserRole2 });

            adminUser.Roles.Add(adminUserRole);
            customerUser1.Roles.Add(customerUserRole1);
            customerUser2.Roles.Add(customerUserRole2);

            admin1.Roles.Add(adminUserRole);

            // ----- Orders + OrderItems -----
            var order1Items = new List<OrderItem>
        {
            new OrderItem
            {
                ProductId = laptop.Id,
                ProductName = laptop.ProductName,
                Quantity = 1,
                UnitPrice = laptop.Price
            },
            new OrderItem
            {
                ProductId = headphones.Id,
                ProductName = headphones.ProductName,
                Quantity = 2,
                UnitPrice = headphones.Price
            }
        };

            var order1 = new Order
            {
                Customer = customer1,
                CustomerId = customer1.Id,
                OrderStatus = OrderStatus.Initiated,
                PaymentStatus = PaymentStatus.NotPaid,
                OrderedOn = DateTime.UtcNow.AddDays(-2),
                DeliveredOn = default,
                Items = order1Items,
                Price = order1Items.Sum(i => i.UnitPrice * i.Quantity)
            };

            foreach (var item in order1Items)
                item.OrderId = order1.Id;

            var order2Items = new List<OrderItem>
        {
            new OrderItem
            {
                ProductId = novel.Id,
                ProductName = novel.ProductName,
                Quantity = 3,
                UnitPrice = novel.Price
            },
            new OrderItem
            {
                ProductId = rice.Id,
                ProductName = rice.ProductName,
                Quantity = 1,
                UnitPrice = rice.Price
            }
        };

            var order2 = new Order
            {
                Customer = customer2,
                CustomerId = customer2.Id,
                OrderStatus = OrderStatus.Completed,
                PaymentStatus = PaymentStatus.Paid,
                OrderedOn = DateTime.UtcNow.AddDays(-10),
                DeliveredOn = DateTime.UtcNow.AddDays(-6),
                Items = order2Items,
                Price = order2Items.Sum(i => i.UnitPrice * i.Quantity)
            };

            foreach (var item in order2Items)
                item.OrderId = order2.Id;

            Orders.AddRange(new[] { order1, order2 });

            customer1.Orders.Add(order1);
            customer2.Orders.Add(order2);
        }
    }
}
