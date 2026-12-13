namespace BookStore.Application.Dtos
{
    public class TopSellingBookDto
    {
        public int BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? CoverImageUrl { get; set; }
        public int QuantitySold { get; set; }
        public decimal Revenue { get; set; }
    }

    public class CustomerContactDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string AddressLine { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string? PostalCode { get; set; }
        public int OrdersCount { get; set; }
        public decimal TotalSpent { get; set; }
        public DateTime LastOrderAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class DashboardDto
    {
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalBooks { get; set; }
        public List<BookDto> LowStockBooks { get; set; } = new();
        public List<OrderDto> RecentOrders { get; set; } = new();
        public List<TopSellingBookDto> TopSellingBooks { get; set; } = new();
    }
}
