using OrderManagementAPI.DTOs;
using OrderManagementAPI.Entities;

namespace OrderManagementAPI.Services
{
    public class ProductService
    {
        public Product CreateProduct(CreateProductRequest request)
        {
            var category = Database.Categories.FirstOrDefault(c => c.Id == request.CategoryId);
            if (category is null)
                throw new ArgumentException($"Category with Id '{request.CategoryId}' does not exist.");

            if (request.Price < 0)
                throw new ArgumentException("Price cannot be negative.");

            if (request.Quantity < 0)
                throw new ArgumentException("Quantity cannot be negative.");

            var product = new Product
            {
                ProductName = request.ProductName,
                CategoryId = category.Id,
                Category = category,
                Price = request.Price,
                Quantity = request.Quantity
            };

            Database.Products.Add(product);
            category.Products.Add(product);

            return product;
        }

        public Product GetProduct(Guid productId)
        {
            var product = Database.Products.FirstOrDefault(p => p.Id == productId);
            if(product == null)
            {
                throw new Exception($"Product with Id '{productId}' does not exist.");
            }
                

            return product;
        }

        public ICollection<ProductDisplayModel> GetProductsByCategory(Guid categoryId)
        {
            return Database.Products
                .Where(p => p.CategoryId ==  categoryId)
                .Select(p => new ProductDisplayModel
                {
                    ProductId = p.Id,
                    ProductName = p.ProductName,
                    CategoryName = p.Category.CategoryName,
                    Price = p.Price,
                }).ToList();
        }

        public Product UpdateProductQuantity(Guid productId, int newQuantity)
        {
            var product = GetProduct(productId);

            if (newQuantity < 0)
                throw new Exception("Quantity cannot be negative.");

            product.Quantity = newQuantity;
            return product;
        }

        public Product UpdateProductPrice(Guid productId, double newPrice)
        {
            var product = GetProduct(productId);

            if (newPrice < 0)
                throw new ArgumentException("Price cannot be negative.");

            product.Price = newPrice;
            return product;
        }

        public Product UpdateProduct(Guid productId, double newPrice, int newQuantity)
        {
            var product = GetProduct(productId);

            if (newPrice < 0)
                throw new ArgumentException("Price cannot be negative.");

            if (newQuantity < 0)
                throw new ArgumentException("Quantity cannot be negative.");

            product.Price = newPrice;
            product.Quantity = newQuantity;
            return product;
        }

        public List<InventoryItem> GetInventory()
        {
            return Database.Products
                .Select(p => new InventoryItem
                {
                    ProductId = p.Id,
                    ProductName = p.ProductName,
                    CategoryName = p.Category.CategoryName ,
                    Price = p.Price,
                    Quantity = p.Quantity
                })
                .OrderBy(p => p.ProductName)
                .ToList();
        }
    }
}
