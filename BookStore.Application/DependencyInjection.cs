using BookStore.Application.Dtos;
using BookStore.Application.IServices;
using BookStore.Application.Services;
using BookStore.Application.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BookStore.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Application services
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IBookService, BookService>();
            services.AddScoped<IReviewService, ReviewService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IAdminService, AdminService>();

            // AutoMapper
            services.AddAutoMapper(typeof(MappingProfile));

            // FluentValidation validators
            services.AddScoped<IValidator<RegisterDto>, RegisterDtoValidator>();
            services.AddScoped<IValidator<LoginDto>, LoginDtoValidator>();
            services.AddScoped<IValidator<UpdateProfileDto>, UpdateProfileDtoValidator>();
            services.AddScoped<IValidator<CategoryUpsertDto>, CategoryUpsertDtoValidator>();
            services.AddScoped<IValidator<BookUpsertDto>, BookUpsertDtoValidator>();
            services.AddScoped<IValidator<CreateReviewDto>, CreateReviewDtoValidator>();
            services.AddScoped<IValidator<CreateOrderDto>, CreateOrderDtoValidator>();

            return services;
        }
    }
}
