using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.Presistance.Configurations
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.ToTable("Reviews", t => t.HasCheckConstraint("CK_Reviews_Rating", "[Rating] BETWEEN 1 AND 5"));
            builder.Property(r => r.Comment).HasMaxLength(2000);
            builder.Property(r => r.ReviewerName).HasMaxLength(150);
            builder.Property(r => r.ReviewerPhone).HasMaxLength(30);

            // One active review per user (when logged in) and per phone number (for guest buyers) per book
            builder.HasIndex(r => new { r.BookId, r.UserId })
                .IsUnique()
                .HasFilter("[IsDeleted] = 0 AND [UserId] IS NOT NULL");

            builder.HasIndex(r => new { r.BookId, r.ReviewerPhone })
                .IsUnique()
                .HasFilter("[IsDeleted] = 0 AND [ReviewerPhone] IS NOT NULL");

            builder.HasOne(r => r.Book)
                .WithMany(b => b.Reviews)
                .HasForeignKey(r => r.BookId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
