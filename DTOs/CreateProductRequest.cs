namespace OrderManagementAPI.DTOs
{
    public record CreateProductRequest
    {
        public Guid CategoryId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; } 
        public Double Price { get; set; } 
    }
}
