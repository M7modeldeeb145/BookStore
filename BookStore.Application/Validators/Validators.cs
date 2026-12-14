using BookStore.Application.Dtos;
using FluentValidation;

namespace BookStore.Application.Validators
{
    public class RegisterDtoValidator : AbstractValidator<RegisterDto>
    {
        public RegisterDtoValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().WithMessage("Full name is required").MaximumLength(150);
            RuleFor(x => x.Email).NotEmpty().WithMessage("Email is required").EmailAddress().WithMessage("Invalid email format").MaximumLength(256);
            RuleFor(x => x.Password).NotEmpty().WithMessage("Password is required").MinimumLength(6).WithMessage("Password must be at least 6 characters");
            RuleFor(x => x.PhoneNumber).MaximumLength(30).When(x => !string.IsNullOrEmpty(x.PhoneNumber));
        }
    }

    public class LoginDtoValidator : AbstractValidator<LoginDto>
    {
        public LoginDtoValidator()
        {
            RuleFor(x => x.Email).NotEmpty().WithMessage("Email is required").EmailAddress();
            RuleFor(x => x.Password).NotEmpty().WithMessage("Password is required");
        }
    }

    public class UpdateProfileDtoValidator : AbstractValidator<UpdateProfileDto>
    {
        public UpdateProfileDtoValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().WithMessage("Full name is required").MaximumLength(150);
            RuleFor(x => x.PhoneNumber).MaximumLength(30).When(x => !string.IsNullOrEmpty(x.PhoneNumber));
        }
    }

    public class CategoryUpsertDtoValidator : AbstractValidator<CategoryUpsertDto>
    {
        public CategoryUpsertDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Category name is required").MaximumLength(100);
            RuleFor(x => x.NameAr).MaximumLength(120).When(x => !string.IsNullOrEmpty(x.NameAr));
            RuleFor(x => x.Description).MaximumLength(500).When(x => !string.IsNullOrEmpty(x.Description));
            RuleFor(x => x.DescriptionAr).MaximumLength(500).When(x => !string.IsNullOrEmpty(x.DescriptionAr));
        }
    }

    public class BookUpsertDtoValidator : AbstractValidator<BookUpsertDto>
    {
        public BookUpsertDtoValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Title is required").MaximumLength(250);
            RuleFor(x => x.TitleAr).MaximumLength(250).When(x => !string.IsNullOrEmpty(x.TitleAr));
            RuleFor(x => x.Author).NotEmpty().WithMessage("Author is required").MaximumLength(200);
            RuleFor(x => x.AuthorAr).MaximumLength(200).When(x => !string.IsNullOrEmpty(x.AuthorAr));
            RuleFor(x => x.Isbn).MaximumLength(20).When(x => !string.IsNullOrEmpty(x.Isbn));
            RuleFor(x => x.Description).MaximumLength(4000).When(x => !string.IsNullOrEmpty(x.Description));
            RuleFor(x => x.DescriptionAr).MaximumLength(4000).When(x => !string.IsNullOrEmpty(x.DescriptionAr));
            RuleFor(x => x.Price).GreaterThan(0).WithMessage("Price must be greater than zero");
            RuleFor(x => x.DiscountPrice)
                .GreaterThan(0).WithMessage("Discount price must be greater than zero")
                .LessThan(x => x.Price).WithMessage("Discount price must be less than regular price")
                .When(x => x.DiscountPrice.HasValue);
            RuleFor(x => x.StockQuantity).GreaterThanOrEqualTo(0).WithMessage("Stock quantity cannot be negative");
            RuleFor(x => x.CategoryId).GreaterThan(0).WithMessage("Category is required");
            RuleFor(x => x.PageCount).GreaterThan(0).When(x => x.PageCount.HasValue);
            RuleFor(x => x.CoverImageUrl).MaximumLength(1000).When(x => !string.IsNullOrEmpty(x.CoverImageUrl));
            RuleFor(x => x.ImageUrls)
                .Must(list => list == null || list.Count <= 10)
                .WithMessage("A maximum of 10 images is allowed");
            RuleForEach(x => x.ImageUrls)
                .MaximumLength(1000).WithMessage("Image URL must not exceed 1000 characters")
                .When(x => x.ImageUrls != null);
        }
    }

    public class CreateReviewDtoValidator : AbstractValidator<CreateReviewDto>
    {
        public CreateReviewDtoValidator()
        {
            RuleFor(x => x.Rating).InclusiveBetween(1, 5).WithMessage("Rating must be between 1 and 5");
            RuleFor(x => x.Comment).MaximumLength(2000).When(x => !string.IsNullOrEmpty(x.Comment));
            RuleFor(x => x.ReviewerName).MaximumLength(150).When(x => !string.IsNullOrEmpty(x.ReviewerName));
            RuleFor(x => x.ReviewerPhone).MaximumLength(30).When(x => !string.IsNullOrEmpty(x.ReviewerPhone));
        }
    }

    public class CreateOrderDtoValidator : AbstractValidator<CreateOrderDto>
    {
        public CreateOrderDtoValidator()
        {
            RuleFor(x => x.Items).NotEmpty().WithMessage("Order must contain at least one item");
            RuleForEach(x => x.Items).ChildRules(item =>
            {
                item.RuleFor(i => i.BookId).GreaterThan(0).WithMessage("Invalid book id");
                item.RuleFor(i => i.Quantity).GreaterThan(0).WithMessage("Quantity must be at least 1");
            });
            RuleFor(x => x.ShippingAddress).NotNull().WithMessage("Shipping address is required");
            When(x => x.ShippingAddress != null, () =>
            {
                RuleFor(x => x.ShippingAddress.FullName).NotEmpty().WithMessage("Recipient full name is required").MaximumLength(150);
                RuleFor(x => x.ShippingAddress.PhoneNumber).NotEmpty().WithMessage("Phone number is required").MaximumLength(30);
                RuleFor(x => x.ShippingAddress.AddressLine).NotEmpty().WithMessage("Address line is required").MaximumLength(300);
                RuleFor(x => x.ShippingAddress.City).NotEmpty().WithMessage("City is required").MaximumLength(100);
                RuleFor(x => x.ShippingAddress.Country).NotEmpty().WithMessage("Country is required").MaximumLength(100);
                RuleFor(x => x.ShippingAddress.PostalCode).MaximumLength(20).When(x => !string.IsNullOrEmpty(x.ShippingAddress.PostalCode));
            });
            RuleFor(x => x.CustomerEmail)
                .EmailAddress().WithMessage("Invalid email format")
                .MaximumLength(256)
                .When(x => !string.IsNullOrWhiteSpace(x.CustomerEmail));
            RuleFor(x => x.PaymentMethod)
                .Equal(BookStore.Domain.Enums.PaymentMethod.CashOnDelivery)
                .WithMessage("Only Cash on Delivery is supported");
            RuleFor(x => x.Notes).MaximumLength(1000).When(x => !string.IsNullOrEmpty(x.Notes));
        }
    }
}
