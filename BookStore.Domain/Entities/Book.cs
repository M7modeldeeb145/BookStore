namespace BookStore.Domain.Entities
{
    public class Book : MainBaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? TitleAr { get; set; }
        public string Author { get; set; } = string.Empty;
        public string? AuthorAr { get; set; }
        public string? Isbn { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }

        public decimal Price { get; set; }
        // Optional sale price; when set it is the price the customer pays
        public decimal? DiscountPrice { get; set; }
        public int StockQuantity { get; set; }

        public string? CoverImageUrl { get; set; }
        public string? Publisher { get; set; }
        public DateTime? PublishedDate { get; set; }
        public int? PageCount { get; set; }
        public string? Language { get; set; }
        public bool IsFeatured { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public ICollection<BookImage> Images { get; set; } = new List<BookImage>();

        // Optimistic concurrency token (prevents overselling stock)
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();

        public decimal FinalPrice => DiscountPrice ?? Price;
    }
}

