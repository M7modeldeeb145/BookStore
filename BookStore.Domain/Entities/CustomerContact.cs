namespace BookStore.Domain.Entities
{
    public class CustomerContact : MainBaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string AddressLine { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string? PostalCode { get; set; }

        public int OrdersCount { get; set; }
        public decimal TotalSpent { get; set; }
        public DateTime LastOrderAt { get; set; } = DateTime.UtcNow;
    }
}
