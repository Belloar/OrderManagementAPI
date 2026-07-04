namespace OrderManagementAPI.DTOs
{
    public record InventoryItem
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
        public string CategoryName { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
    }
}
