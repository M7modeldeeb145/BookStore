using BookStore.Application.Dtos;
using BookStore.Application.IServices;
using BookStore.Application.Shared;
using BookStore.Domain.Entities;
using BookStore.Domain.Enums;
using BookStore.Domain.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Application.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _uow;
        private readonly IValidator<CreateReviewDto> _validator;

        public ReviewService(IUnitOfWork uow, IValidator<CreateReviewDto> validator)
        {
            _uow = uow;
            _validator = validator;
        }

        public async Task<ResponseResult> GetByBookAsync(int bookId)
        {
            var bookExists = await _uow.Repository<Book>().AnyAsync(b => b.Id == bookId);
            if (!bookExists)
                return ResponseResult.NotFound("Book not found", "الكتاب غير موجود");

            var reviews = await _uow.Repository<Review>().Query()
                .AsNoTracking()
                .Where(r => r.BookId == bookId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new ReviewDto
                {
                    Id = r.Id,
                    BookId = r.BookId,
                    UserId = r.UserId,
                    UserName = !string.IsNullOrEmpty(r.ReviewerName)
                        ? r.ReviewerName
                        : (r.User != null ? r.User.FullName : "Customer"),
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();

            return ResponseResult.Success(reviews, "Reviews retrieved successfully");
        }

        public async Task<ResponseResult> CreateAsync(int bookId, int? userId, CreateReviewDto dto)
        {
            var validation = await _validator.ValidateAsync(dto);
            if (!validation.IsValid) return ResponseResult.Invalid(validation);

            var bookExists = await _uow.Repository<Book>().AnyAsync(b => b.Id == bookId);
            if (!bookExists)
                return ResponseResult.NotFound("Book not found", "الكتاب غير موجود");

            if (userId.HasValue && userId.Value > 0)
            {
                var alreadyReviewed = await _uow.Repository<Review>()
                    .AnyAsync(r => r.BookId == bookId && r.UserId == userId.Value);
                if (alreadyReviewed)
                    return ResponseResult.Exists("You have already reviewed this book", "لقد قمت بتقييم هذا المصحف بالفعل");

                var user = await _uow.Repository<User>().GetAsync(u => u.Id == userId.Value, asNoTracking: true);
                var review = new Review
                {
                    BookId = bookId,
                    UserId = userId.Value,
                    ReviewerName = user?.FullName,
                    Rating = dto.Rating,
                    Comment = string.IsNullOrWhiteSpace(dto.Comment) ? null : dto.Comment.Trim()
                };

                await _uow.Repository<Review>().CreateAsync(review);
                await _uow.SaveAsync();

                var created = new ReviewDto
                {
                    Id = review.Id,
                    BookId = review.BookId,
                    UserId = review.UserId,
                    UserName = user?.FullName ?? "Customer",
                    Rating = review.Rating,
                    Comment = review.Comment,
                    CreatedAt = review.CreatedAt
                };

                return ResponseResult.Created(created, "Review submitted successfully", "تم إرسال التقييم بنجاح");
            }

            // Guest verified-buyer review
            if (string.IsNullOrWhiteSpace(dto.ReviewerName))
                return ResponseResult.Fail(400, "Your name is required", "يرجى إدخال اسمك");

            if (string.IsNullOrWhiteSpace(dto.ReviewerPhone))
                return ResponseResult.Fail(400, "Phone number is required to verify your order", "يرجى إدخال رقم الهاتف المستخدم في الطلب للتحقق");

            var normalizedPhone = NormalizePhoneKey(dto.ReviewerPhone);
            if (normalizedPhone.Length < 8)
                return ResponseResult.Fail(400, "Please enter a valid phone number", "يرجى إدخال رقم هاتف صحيح");

            // Check that a non-cancelled order for this book exists with a matching phone number
            var bookOrderPhones = await _uow.Repository<Order>().Query()
                .AsNoTracking()
                .Where(o => o.Status != OrderStatus.Cancelled && o.Items.Any(i => i.BookId == bookId))
                .Select(o => o.ShippingPhoneNumber)
                .ToListAsync();

            var hasPurchased = bookOrderPhones.Any(p => NormalizePhoneKey(p) == normalizedPhone);
            if (!hasPurchased)
                return ResponseResult.Fail(400,
                    "Only customers who ordered this Mushaf can submit a review. Please use the phone number from your order.",
                    "يمكن فقط للعملاء الذين طلبوا هذا المصحف إضافة تقييم. يرجى استخدام رقم الهاتف المسجّل في الطلب.");

            var alreadyReviewedByPhone = await _uow.Repository<Review>()
                .AnyAsync(r => r.BookId == bookId && r.ReviewerPhone == normalizedPhone);
            if (alreadyReviewedByPhone)
                return ResponseResult.Exists(
                    "You have already submitted a review for this Mushaf",
                    "لقد قمت بتقييم هذا المصحف بالفعل");

            var guestReview = new Review
            {
                BookId = bookId,
                UserId = null,
                ReviewerName = dto.ReviewerName.Trim(),
                ReviewerPhone = normalizedPhone,
                Rating = dto.Rating,
                Comment = string.IsNullOrWhiteSpace(dto.Comment) ? null : dto.Comment.Trim()
            };

            await _uow.Repository<Review>().CreateAsync(guestReview);
            await _uow.SaveAsync();

            var guestCreated = new ReviewDto
            {
                Id = guestReview.Id,
                BookId = guestReview.BookId,
                UserId = null,
                UserName = guestReview.ReviewerName,
                Rating = guestReview.Rating,
                Comment = guestReview.Comment,
                CreatedAt = guestReview.CreatedAt
            };

            return ResponseResult.Created(guestCreated, "Thank you for your review!", "جزاك الله خيراً! تم إرسال تقييمك بنجاح");
        }

        public async Task<ResponseResult> DeleteAsync(int bookId, int reviewId, int requesterId, bool isAdmin)
        {
            var review = await _uow.Repository<Review>().GetAsync(r => r.Id == reviewId && r.BookId == bookId);
            if (review == null)
                return ResponseResult.NotFound("Review not found", "التقييم غير موجود");

            if (!isAdmin && review.UserId != requesterId)
                return ResponseResult.Forbidden("You can only delete your own reviews");

            await _uow.Repository<Review>().SoftDeleteAsync(reviewId);
            await _uow.SaveAsync();

            return ResponseResult.Success(null, "Review deleted successfully", "تم حذف التقييم بنجاح");
        }

        private static string NormalizePhoneKey(string raw)
        {
            var digits = new string(raw.Where(char.IsDigit).ToArray());
            // Match on the last 10 digits (e.g. 01020291223, +201020291223, 201020291223 -> 1020291223)
            return digits.Length > 10 ? digits[^10..] : digits;
        }
    }
}
