namespace OrderManagementAPI.DTOs
{
    public record ProductDto
    {
        public Guid ProductId { get; set; }
        public int quantity { get; set; }
    }
}
