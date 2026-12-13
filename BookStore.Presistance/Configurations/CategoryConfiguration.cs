using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Presistance.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories");
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.Property(c => c.NameAr).HasMaxLength(120);
            builder.Property(c => c.Description).HasMaxLength(500);
            builder.Property(c => c.DescriptionAr).HasMaxLength(500);
            builder.HasIndex(c => c.Name).IsUnique().HasFilter("[IsDeleted] = 0");
        }
    }
}
