namespace OrderManagement.Api.Domain.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "CREATED";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
