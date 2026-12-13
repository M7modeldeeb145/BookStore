namespace BookStore.Domain.Entities
{
    public class BookImage : MainBaseEntity
    {
        public int BookId { get; set; }
        public Book? Book { get; set; }

        public string ImageUrl { get; set; } = string.Empty;
        public int SortOrder { get; set; }
    }
}
