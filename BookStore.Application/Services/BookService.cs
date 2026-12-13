using BookStore.Application.Dtos;
using BookStore.Application.IServices;
using BookStore.Application.Shared;
using BookStore.Domain.Entities;
using BookStore.Domain.Enums;
using BookStore.Domain.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BookStore.Application.Services
{
    public class BookService : IBookService
    {
        private readonly IUnitOfWork _uow;
        private readonly IValidator<BookUpsertDto> _validator;

        public BookService(IUnitOfWork uow, IValidator<BookUpsertDto> validator)
        {
            _uow = uow;
            _validator = validator;
        }

        public static Expression<Func<Book, BookDto>> ProjectToDto => b => new BookDto
        {
            Id = b.Id,
            Title = b.Title,
            TitleAr = b.TitleAr,
            Author = b.Author,
            AuthorAr = b.AuthorAr,
            Isbn = b.Isbn,
            Description = b.Description,
            DescriptionAr = b.DescriptionAr,
            Price = b.Price,
            DiscountPrice = b.DiscountPrice,
            FinalPrice = b.DiscountPrice ?? b.Price,
            StockQuantity = b.StockQuantity,
            CoverImageUrl = b.CoverImageUrl,
            ImageUrls = b.Images
                .Where(i => !i.IsDeleted)
                .OrderBy(i => i.SortOrder)
                .ThenBy(i => i.Id)
                .Select(i => i.ImageUrl)
                .ToList(),
            Publisher = b.Publisher,
            PublishedDate = b.PublishedDate,
            PageCount = b.PageCount,
            Language = b.Language,
            IsFeatured = b.IsFeatured,
            CategoryId = b.CategoryId,
            CategoryName = b.Category != null ? b.Category.Name : string.Empty,
            CategoryNameAr = b.Category != null ? b.Category.NameAr : null,
            AverageRating = b.Reviews.Any(r => !r.IsDeleted)
                ? Math.Round(b.Reviews.Where(r => !r.IsDeleted).Average(r => (double)r.Rating), 2)
                : 0,
            ReviewCount = b.Reviews.Count(r => !r.IsDeleted),
            SoldCount = b.OrderItems
                .Where(oi => !oi.IsDeleted && oi.Order != null && !oi.Order.IsDeleted && oi.Order.Status != OrderStatus.Cancelled)
                .Sum(oi => (int?)oi.Quantity) ?? 0,
            CreatedAt = b.CreatedAt
        };

        public async Task<ResponseResult> GetAllAsync(BookQueryParams query)
        {
            var page = Math.Max(1, query.Page);
            var pageSize = Math.Clamp(query.PageSize, 1, 100);

            var booksQuery = _uow.Repository<Book>().Query().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var term = query.Search.Trim().ToLower();
                booksQuery = booksQuery.Where(b =>
                    b.Title.ToLower().Contains(term) ||
                    (b.TitleAr != null && b.TitleAr.ToLower().Contains(term)) ||
                    b.Author.ToLower().Contains(term) ||
                    (b.AuthorAr != null && b.AuthorAr.ToLower().Contains(term)) ||
                    (b.Isbn != null && b.Isbn.ToLower().Contains(term)));
            }

            if (query.CategoryId.HasValue)
                booksQuery = booksQuery.Where(b => b.CategoryId == query.CategoryId.Value);

            if (query.MinPrice.HasValue)
                booksQuery = booksQuery.Where(b => (b.DiscountPrice ?? b.Price) >= query.MinPrice.Value);

            if (query.MaxPrice.HasValue)
                booksQuery = booksQuery.Where(b => (b.DiscountPrice ?? b.Price) <= query.MaxPrice.Value);

            if (query.InStock == true)
                booksQuery = booksQuery.Where(b => b.StockQuantity > 0);

            if (query.Featured == true)
                booksQuery = booksQuery.Where(b => b.IsFeatured);

            var totalCount = await booksQuery.CountAsync();

            var projected = booksQuery.Select(ProjectToDto);

            projected = (query.SortBy?.ToLowerInvariant()) switch
            {
                "price_asc" => projected.OrderBy(b => b.FinalPrice).ThenBy(b => b.Title),
                "price_desc" => projected.OrderByDescending(b => b.FinalPrice).ThenBy(b => b.Title),
                "title" => projected.OrderBy(b => b.Title),
                "rating" => projected.OrderByDescending(b => b.AverageRating).ThenByDescending(b => b.ReviewCount),
                "bestselling" => projected.OrderByDescending(b => b.SoldCount).ThenByDescending(b => b.AverageRating),
                _ => projected.OrderByDescending(b => b.CreatedAt).ThenByDescending(b => b.Id)
            };

            var items = await projected
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return ResponseResult.Paged(new PagedList<BookDto> { Items = items, TotalCount = totalCount }, "Books retrieved successfully");
        }

        public async Task<ResponseResult> GetByIdAsync(int id)
        {
            var book = await _uow.Repository<Book>().Query()
                .AsNoTracking()
                .Where(b => b.Id == id)
                .Select(ProjectToDto)
                .FirstOrDefaultAsync();

            if (book == null)
                return ResponseResult.NotFound("Book not found", "الكتاب غير موجود");

            return ResponseResult.Success(book, "Book details retrieved successfully");
        }

        public async Task<ResponseResult> CreateAsync(BookUpsertDto dto)
        {
            var validation = await _validator.ValidateAsync(dto);
            if (!validation.IsValid) return ResponseResult.Invalid(validation);

            var categoryExists = await _uow.Repository<Category>().AnyAsync(c => c.Id == dto.CategoryId);
            if (!categoryExists)
                return ResponseResult.Fail(400, "Selected category does not exist", "التصنيف المحدد غير موجود");

            var title = dto.Title.Trim();
            var titleExists = await _uow.Repository<Book>().AnyAsync(b => b.Title.ToLower() == title.ToLower());
            if (titleExists)
                return ResponseResult.Exists("A book with the same title already exists", "يوجد كتاب بنفس العنوان بالفعل");

            var normalizedImages = NormalizeImages(dto.CoverImageUrl, dto.ImageUrls);
            var primaryCover = normalizedImages.FirstOrDefault();

            var book = new Book
            {
                Title = title,
                TitleAr = string.IsNullOrWhiteSpace(dto.TitleAr) ? null : dto.TitleAr.Trim(),
                Author = dto.Author.Trim(),
                AuthorAr = string.IsNullOrWhiteSpace(dto.AuthorAr) ? null : dto.AuthorAr.Trim(),
                Isbn = string.IsNullOrWhiteSpace(dto.Isbn) ? null : dto.Isbn.Trim(),
                Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
                DescriptionAr = string.IsNullOrWhiteSpace(dto.DescriptionAr) ? null : dto.DescriptionAr.Trim(),
                Price = dto.Price,
                DiscountPrice = dto.DiscountPrice,
                StockQuantity = dto.StockQuantity,
                CoverImageUrl = primaryCover,
                Publisher = string.IsNullOrWhiteSpace(dto.Publisher) ? null : dto.Publisher.Trim(),
                PublishedDate = dto.PublishedDate,
                PageCount = dto.PageCount,
                Language = string.IsNullOrWhiteSpace(dto.Language) ? null : dto.Language.Trim(),
                IsFeatured = dto.IsFeatured,
                CategoryId = dto.CategoryId,
                Images = normalizedImages.Select((url, idx) => new BookImage
                {
                    ImageUrl = url,
                    SortOrder = idx,
                    CreatedAt = DateTime.UtcNow
                }).ToList()
            };

            await _uow.Repository<Book>().CreateAsync(book);
            await _uow.SaveAsync();

            var created = await _uow.Repository<Book>().Query()
                .AsNoTracking()
                .Where(b => b.Id == book.Id)
                .Select(ProjectToDto)
                .FirstAsync();

            return ResponseResult.Created(created, "Book created successfully", "تم إنشاء الكتاب بنجاح");
        }

        public async Task<ResponseResult> UpdateAsync(int id, BookUpsertDto dto)
        {
            var validation = await _validator.ValidateAsync(dto);
            if (!validation.IsValid) return ResponseResult.Invalid(validation);

            var book = await _uow.Repository<Book>().GetAsync(b => b.Id == id);
            if (book == null)
                return ResponseResult.NotFound("Book not found", "الكتاب غير موجود");

            var categoryExists = await _uow.Repository<Category>().AnyAsync(c => c.Id == dto.CategoryId);
            if (!categoryExists)
                return ResponseResult.Fail(400, "Selected category does not exist", "التصنيف المحدد غير موجود");

            var title = dto.Title.Trim();
            var titleExists = await _uow.Repository<Book>().AnyAsync(b => b.Title.ToLower() == title.ToLower() && b.Id != id);
            if (titleExists)
                return ResponseResult.Exists("A book with the same title already exists", "يوجد كتاب بنفس العنوان بالفعل");

            var normalizedImages = NormalizeImages(dto.CoverImageUrl, dto.ImageUrls);
            var primaryCover = normalizedImages.FirstOrDefault();

            book.Title = title;
            book.TitleAr = string.IsNullOrWhiteSpace(dto.TitleAr) ? null : dto.TitleAr.Trim();
            book.Author = dto.Author.Trim();
            book.AuthorAr = string.IsNullOrWhiteSpace(dto.AuthorAr) ? null : dto.AuthorAr.Trim();
            book.Isbn = string.IsNullOrWhiteSpace(dto.Isbn) ? null : dto.Isbn.Trim();
            book.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
            book.DescriptionAr = string.IsNullOrWhiteSpace(dto.DescriptionAr) ? null : dto.DescriptionAr.Trim();
            book.Price = dto.Price;
            book.DiscountPrice = dto.DiscountPrice;
            book.StockQuantity = dto.StockQuantity;
            book.CoverImageUrl = primaryCover;
            book.Publisher = string.IsNullOrWhiteSpace(dto.Publisher) ? null : dto.Publisher.Trim();
            book.PublishedDate = dto.PublishedDate;
            book.PageCount = dto.PageCount;
            book.Language = string.IsNullOrWhiteSpace(dto.Language) ? null : dto.Language.Trim();
            book.IsFeatured = dto.IsFeatured;
            book.CategoryId = dto.CategoryId;

            // Replace existing book images with the new ordered list
            var existingImages = await _uow.Repository<BookImage>().GetAllAsync(i => i.BookId == id);
            foreach (var img in existingImages)
            {
                await _uow.Repository<BookImage>().HardDeleteAsync(img.Id);
            }
            for (var i = 0; i < normalizedImages.Count; i++)
            {
                await _uow.Repository<BookImage>().CreateAsync(new BookImage
                {
                    BookId = id,
                    ImageUrl = normalizedImages[i],
                    SortOrder = i
                });
            }

            _uow.Repository<Book>().Update(book);
            await _uow.SaveAsync();

            var updated = await _uow.Repository<Book>().Query()
                .AsNoTracking()
                .Where(b => b.Id == id)
                .Select(ProjectToDto)
                .FirstAsync();

            return ResponseResult.Success(updated, "Book updated successfully", "تم تحديث الكتاب بنجاح");
        }

        public async Task<ResponseResult> DeleteAsync(int id)
        {
            var book = await _uow.Repository<Book>().GetAsync(b => b.Id == id);
            if (book == null)
                return ResponseResult.NotFound("Book not found", "الكتاب غير موجود");

            await _uow.Repository<Book>().SoftDeleteAsync(id);
            await _uow.SaveAsync();

            return ResponseResult.Success(null, "Book deleted successfully", "تم حذف الكتاب بنجاح");
        }

        private static List<string> NormalizeImages(string? coverImageUrl, List<string>? imageUrls)
        {
            var result = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (!string.IsNullOrWhiteSpace(coverImageUrl))
            {
                var trimmed = coverImageUrl.Trim();
                if (seen.Add(trimmed)) result.Add(trimmed);
            }

            if (imageUrls != null)
            {
                foreach (var url in imageUrls)
                {
                    if (string.IsNullOrWhiteSpace(url)) continue;
                    var trimmed = url.Trim();
                    if (seen.Add(trimmed)) result.Add(trimmed);
                }
            }

            return result;
        }
    }
}
