namespace BookStore.Application.Dtos
{
    public class ReviewDto
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int? UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateReviewDto
    {
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public string? ReviewerName { get; set; }
        public string? ReviewerPhone { get; set; }
    }
}
