namespace BookStore.Domain.Entities
{
    public class Review : MainBaseEntity
    {
        public int BookId { get; set; }
        public Book? Book { get; set; }

        public int? UserId { get; set; }
        public User? User { get; set; }

        public string? ReviewerName { get; set; }
        public string? ReviewerPhone { get; set; }

        public int Rating { get; set; }
        public string? Comment { get; set; }
    }
}
