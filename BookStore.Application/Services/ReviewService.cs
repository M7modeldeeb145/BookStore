using BookStore.Application.Dtos;
using BookStore.Application.IServices;
using BookStore.Application.Shared;
using BookStore.Domain.Entities;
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
                    UserName = r.User != null ? r.User.FullName : "Customer",
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();

            return ResponseResult.Success(reviews, "Reviews retrieved successfully");
        }

        public async Task<ResponseResult> CreateAsync(int bookId, int userId, CreateReviewDto dto)
        {
            var validation = await _validator.ValidateAsync(dto);
            if (!validation.IsValid) return ResponseResult.Invalid(validation);

            var bookExists = await _uow.Repository<Book>().AnyAsync(b => b.Id == bookId);
            if (!bookExists)
                return ResponseResult.NotFound("Book not found", "الكتاب غير موجود");

            var alreadyReviewed = await _uow.Repository<Review>()
                .AnyAsync(r => r.BookId == bookId && r.UserId == userId);
            if (alreadyReviewed)
                return ResponseResult.Exists("You have already reviewed this book", "لقد قمت بتقييم هذا الكتاب بالفعل");

            var review = new Review
            {
                BookId = bookId,
                UserId = userId,
                Rating = dto.Rating,
                Comment = string.IsNullOrWhiteSpace(dto.Comment) ? null : dto.Comment.Trim()
            };

            await _uow.Repository<Review>().CreateAsync(review);
            await _uow.SaveAsync();

            var user = await _uow.Repository<User>().GetAsync(u => u.Id == userId, asNoTracking: true);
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
    }
}
