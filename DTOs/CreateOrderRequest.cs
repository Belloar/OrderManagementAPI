namespace OrderManagementAPI.DTOs
{
    public record CreateOrderRequest
    {
        public Guid CustomerId { get; set; }
        public DateTime DateOrdered { get; set; }
        public ICollection<ProductDto> OrderedProducts { get; set; }

    }
}
