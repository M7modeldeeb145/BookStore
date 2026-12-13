namespace BookStore.Domain.Entities
{
    public class Category : MainBaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? NameAr { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
