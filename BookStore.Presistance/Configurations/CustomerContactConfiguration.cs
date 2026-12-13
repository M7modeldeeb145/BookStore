using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Presistance.Configurations
{
    public class CustomerContactConfiguration : IEntityTypeConfiguration<CustomerContact>
    {
        public void Configure(EntityTypeBuilder<CustomerContact> builder)
        {
            builder.ToTable("CustomerContacts");
            builder.Property(c => c.FullName).IsRequired().HasMaxLength(150);
            builder.Property(c => c.PhoneNumber).IsRequired().HasMaxLength(30);
            builder.Property(c => c.Email).HasMaxLength(256);
            builder.Property(c => c.AddressLine).IsRequired().HasMaxLength(300);
            builder.Property(c => c.City).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Country).IsRequired().HasMaxLength(100);
            builder.Property(c => c.PostalCode).HasMaxLength(20);
            builder.Property(c => c.TotalSpent).HasPrecision(18, 2);

            builder.HasIndex(c => c.PhoneNumber).IsUnique().HasFilter("[IsDeleted] = 0");
        }
    }
}
