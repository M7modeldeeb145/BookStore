using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Presistance.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders");
            builder.Property(o => o.OrderNumber).IsRequired().HasMaxLength(30);
            builder.HasIndex(o => o.OrderNumber).IsUnique();

            builder.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
            builder.Property(o => o.PaymentMethod).HasConversion<string>().HasMaxLength(20);
            builder.Property(o => o.PaymentStatus).HasConversion<string>().HasMaxLength(20);

            builder.Property(o => o.Subtotal).HasPrecision(18, 2);
            builder.Property(o => o.ShippingFee).HasPrecision(18, 2);
            builder.Property(o => o.Total).HasPrecision(18, 2);

            builder.Property(o => o.CustomerEmail).HasMaxLength(256);
            builder.Property(o => o.ShippingFullName).IsRequired().HasMaxLength(150);
            builder.Property(o => o.ShippingPhoneNumber).IsRequired().HasMaxLength(30);
            builder.Property(o => o.ShippingAddressLine).IsRequired().HasMaxLength(300);
            builder.Property(o => o.ShippingCity).IsRequired().HasMaxLength(100);
            builder.Property(o => o.ShippingCountry).IsRequired().HasMaxLength(100);
            builder.Property(o => o.ShippingPostalCode).HasMaxLength(20);
            builder.Property(o => o.Notes).HasMaxLength(1000);

            builder.HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
