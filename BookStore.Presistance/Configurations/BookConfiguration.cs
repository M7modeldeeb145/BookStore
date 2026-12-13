using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Presistance.Configurations
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.ToTable("Books");
            builder.Property(b => b.Title).IsRequired().HasMaxLength(250);
            builder.Property(b => b.TitleAr).HasMaxLength(250);
            builder.Property(b => b.Author).IsRequired().HasMaxLength(200);
            builder.Property(b => b.AuthorAr).HasMaxLength(200);
            builder.Property(b => b.Isbn).HasMaxLength(20);
            builder.Property(b => b.Description).HasMaxLength(4000);
            builder.Property(b => b.DescriptionAr).HasMaxLength(4000);
            builder.Property(b => b.Price).HasPrecision(18, 2);
            builder.Property(b => b.DiscountPrice).HasPrecision(18, 2);
            builder.Property(b => b.StockQuantity).HasDefaultValue(0);
            builder.Property(b => b.CoverImageUrl).HasMaxLength(1000);
            builder.Property(b => b.Publisher).HasMaxLength(200);
            builder.Property(b => b.Language).HasMaxLength(50);
            builder.Property(b => b.RowVersion).IsRowVersion();
            builder.Ignore(b => b.FinalPrice);

            builder.HasIndex(b => b.Title);
            builder.HasIndex(b => b.CategoryId);

            builder.HasOne(b => b.Category)
                .WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

