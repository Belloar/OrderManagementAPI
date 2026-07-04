using OrderManagementAPI.Entities;

namespace OrderManagementAPI.Services
{
    public static class AdminService
    {
        // ---------- CREATE ----------

        public static Product CreateProduct(string productName, Guid categoryId, double price, int quantity)
        {
            var category = Database.Categories.FirstOrDefault(c => c.Id == categoryId);
            if (category is null)
                throw new ArgumentException($"Category with Id '{categoryId}' does not exist.");

            if (price < 0)
                throw new ArgumentException("Price cannot be negative.");

            if (quantity < 0)
                throw new ArgumentException("Quantity cannot be negative.");

            var product = new Product
            {
                ProductName = productName,
                CategoryId = category.Id,
                Category = category,
                Price = price,
                Quantity = quantity
            };

            Database.Products.Add(product);
            category.Products.Add(product);

            return product;
        }

        // ---------- UPDATE: QUANTITY ONLY ----------

        public static Product UpdateProductQuantity(Guid productId, int newQuantity)
        {
            var product = GetProductOrThrow(productId);

            if (newQuantity < 0)
                throw new ArgumentException("Quantity cannot be negative.");

            product.Quantity = newQuantity;
            return product;
        }

        // ---------- UPDATE: PRICE ONLY ----------

        public static Product UpdateProductPrice(Guid productId, double newPrice)
        {
            var product = GetProductOrThrow(productId);

            if (newPrice < 0)
                throw new ArgumentException("Price cannot be negative.");

            product.Price = newPrice;
            return product;
        }

        // ---------- UPDATE: BOTH PRICE AND QUANTITY ----------

        public static Product UpdateProduct(Guid productId, double newPrice, int newQuantity)
        {
            var product = GetProductOrThrow(productId);

            if (newPrice < 0)
                throw new ArgumentException("Price cannot be negative.");

            if (newQuantity < 0)
                throw new ArgumentException("Quantity cannot be negative.");

            product.Price = newPrice;
            product.Quantity = newQuantity;
            return product;
        }

        // ---------- INVENTORY VIEW ----------

        public static List<InventoryItem> GetInventory()
        {
            return Database.Products
                .Select(p => new InventoryItem
                {
                    ProductId = p.Id,
                    ProductName = p.ProductName,
                    CategoryName = p.Category?.CategoryName ?? "Uncategorized",
                    Price = p.Price,
                    Quantity = p.Quantity
                })
                .OrderBy(p => p.ProductName)
                .ToList();
        }

        // ---------- VIEW ALL ORDERS ----------

        public static List<Order> ViewAllOrders()
        {
            // Returns every order regardless of status (Initiated, Pending, Delivered, etc.)
            return Database.Orders
                .OrderByDescending(o => o.OrderedOn)
                .ToList();
        }

        // ---------- HELPER ----------

        private static Product GetProductOrThrow(Guid productId)
        {
            var product = Database.Products.FirstOrDefault(p => p.Id == productId);
            if (product is null)
                throw new ArgumentException($"Product with Id '{productId}' does not exist.");

            return product;
        }
    }

    // Simple DTO for a clean inventory view (avoids exposing full Product/Category graph)
    public class InventoryItem
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
        public string CategoryName { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
    }
}
