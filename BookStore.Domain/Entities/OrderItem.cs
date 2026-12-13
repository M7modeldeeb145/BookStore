namespace BookStore.Domain.Entities
{
    public class OrderItem : MainBaseEntity
    {
        public int OrderId { get; set; }
        public Order? Order { get; set; }

        public int BookId { get; set; }
        public Book? Book { get; set; }

        // Snapshot values at the time of purchase
        public string BookTitle { get; set; } = string.Empty;
        public string? CoverImageUrl { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal { get; set; }
    }
}
