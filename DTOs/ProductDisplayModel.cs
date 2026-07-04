namespace OrderManagementAPI.DTOs
{
    public record ProductDisplayModel
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
        public string CategoryName { get; set; }
        public double Price { get; set; }
    }
}
