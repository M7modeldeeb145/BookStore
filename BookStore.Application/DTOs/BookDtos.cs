namespace BookStore.Application.Dtos
{
    public class BookDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? TitleAr { get; set; }
        public string Author { get; set; } = string.Empty;
        public string? AuthorAr { get; set; }
        public string? Isbn { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public decimal FinalPrice { get; set; }
        public int StockQuantity { get; set; }
        public string? CoverImageUrl { get; set; }
        public List<string> ImageUrls { get; set; } = new();
        public string? Publisher { get; set; }
        public DateTime? PublishedDate { get; set; }
        public int? PageCount { get; set; }
        public string? Language { get; set; }
        public bool IsFeatured { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? CategoryNameAr { get; set; }
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public int SoldCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class BookUpsertDto
    {
        public string Title { get; set; } = string.Empty;
        public string? TitleAr { get; set; }
        public string Author { get; set; } = string.Empty;
        public string? AuthorAr { get; set; }
        public string? Isbn { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public int StockQuantity { get; set; }
        public string? CoverImageUrl { get; set; }
        public List<string>? ImageUrls { get; set; }
        public string? Publisher { get; set; }
        public DateTime? PublishedDate { get; set; }
        public int? PageCount { get; set; }
        public string? Language { get; set; }
        public bool IsFeatured { get; set; }
        public int CategoryId { get; set; }
    }

    public class BookQueryParams
    {
        public string? Search { get; set; }
        public int? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public bool? InStock { get; set; }
        public bool? Featured { get; set; }
        public string? SortBy { get; set; } = "newest";
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;
    }
}
