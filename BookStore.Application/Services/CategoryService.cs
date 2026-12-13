using BookStore.Application.Dtos;
using BookStore.Application.IServices;
using BookStore.Application.Shared;
using BookStore.Domain.Entities;
using BookStore.Domain.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _uow;
        private readonly IValidator<CategoryUpsertDto> _validator;

        public CategoryService(IUnitOfWork uow, IValidator<CategoryUpsertDto> validator)
        {
            _uow = uow;
            _validator = validator;
        }

        public async Task<ResponseResult> GetAllAsync()
        {
            var categories = await _uow.Repository<Category>().Query()
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    NameAr = c.NameAr,
                    Description = c.Description,
                    DescriptionAr = c.DescriptionAr,
                    BookCount = c.Books.Count(b => !b.IsDeleted)
                })
                .ToListAsync();

            return ResponseResult.Success(categories, "Categories retrieved successfully");
        }

        public async Task<ResponseResult> GetByIdAsync(int id)
        {
            var category = await _uow.Repository<Category>().Query()
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    NameAr = c.NameAr,
                    Description = c.Description,
                    DescriptionAr = c.DescriptionAr,
                    BookCount = c.Books.Count(b => !b.IsDeleted)
                })
                .FirstOrDefaultAsync();

            if (category == null)
                return ResponseResult.NotFound("Category not found", "التصنيف غير موجود");

            return ResponseResult.Success(category, "Category retrieved successfully");
        }

        public async Task<ResponseResult> CreateAsync(CategoryUpsertDto dto)
        {
            var validation = await _validator.ValidateAsync(dto);
            if (!validation.IsValid) return ResponseResult.Invalid(validation);

            var name = dto.Name.Trim();
            var exists = await _uow.Repository<Category>().AnyAsync(c => c.Name.ToLower() == name.ToLower());
            if (exists)
                return ResponseResult.Exists("A category with this name already exists", "يوجد تصنيف بهذا الاسم بالفعل");

            var category = new Category
            {
                Name = name,
                NameAr = string.IsNullOrWhiteSpace(dto.NameAr) ? null : dto.NameAr.Trim(),
                Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
                DescriptionAr = string.IsNullOrWhiteSpace(dto.DescriptionAr) ? null : dto.DescriptionAr.Trim()
            };

            await _uow.Repository<Category>().CreateAsync(category);
            await _uow.SaveAsync();

            var resultDto = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                NameAr = category.NameAr,
                Description = category.Description,
                DescriptionAr = category.DescriptionAr,
                BookCount = 0
            };

            return ResponseResult.Created(resultDto, "Category created successfully", "تم إنشاء التصنيف بنجاح");
        }

        public async Task<ResponseResult> UpdateAsync(int id, CategoryUpsertDto dto)
        {
            var validation = await _validator.ValidateAsync(dto);
            if (!validation.IsValid) return ResponseResult.Invalid(validation);

            var category = await _uow.Repository<Category>().GetAsync(c => c.Id == id);
            if (category == null)
                return ResponseResult.NotFound("Category not found", "التصنيف غير موجود");

            var name = dto.Name.Trim();
            var exists = await _uow.Repository<Category>().AnyAsync(c => c.Name.ToLower() == name.ToLower() && c.Id != id);
            if (exists)
                return ResponseResult.Exists("A category with this name already exists", "يوجد تصنيف بهذا الاسم بالفعل");

            category.Name = name;
            category.NameAr = string.IsNullOrWhiteSpace(dto.NameAr) ? null : dto.NameAr.Trim();
            category.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
            category.DescriptionAr = string.IsNullOrWhiteSpace(dto.DescriptionAr) ? null : dto.DescriptionAr.Trim();

            _uow.Repository<Category>().Update(category);
            await _uow.SaveAsync();

            var bookCount = await _uow.Repository<Book>().CountAsync(b => b.CategoryId == id);
            var resultDto = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                NameAr = category.NameAr,
                Description = category.Description,
                DescriptionAr = category.DescriptionAr,
                BookCount = bookCount
            };

            return ResponseResult.Success(resultDto, "Category updated successfully", "تم تحديث التصنيف بنجاح");
        }

        public async Task<ResponseResult> DeleteAsync(int id)
        {
            var category = await _uow.Repository<Category>().GetAsync(c => c.Id == id);
            if (category == null)
                return ResponseResult.NotFound("Category not found", "التصنيف غير موجود");

            var hasBooks = await _uow.Repository<Book>().AnyAsync(b => b.CategoryId == id);
            if (hasBooks)
                return ResponseResult.Fail(400, "Cannot delete a category that still has books. Reassign or remove its books first.", "لا يمكن حذف تصنيف يحتوي على كتب");

            await _uow.Repository<Category>().SoftDeleteAsync(id);
            await _uow.SaveAsync();

            return ResponseResult.Success(null, "Category deleted successfully", "تم حذف التصنيف بنجاح");
        }
    }
}
