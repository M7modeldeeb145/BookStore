using BookStore.Application.Dtos;
using BookStore.Application.Shared;

namespace BookStore.Application.IServices
{
    public interface IAuthService
    {
        Task<ResponseResult> RegisterAsync(RegisterDto dto);
        Task<ResponseResult> LoginAsync(LoginDto dto);
        Task<ResponseResult> GetMeAsync(int userId);
        Task<ResponseResult> UpdateProfileAsync(int userId, UpdateProfileDto dto);
    }

    public interface ICategoryService
    {
        Task<ResponseResult> GetAllAsync();
        Task<ResponseResult> GetByIdAsync(int id);
        Task<ResponseResult> CreateAsync(CategoryUpsertDto dto);
        Task<ResponseResult> UpdateAsync(int id, CategoryUpsertDto dto);
        Task<ResponseResult> DeleteAsync(int id);
    }

    public interface IBookService
    {
        Task<ResponseResult> GetAllAsync(BookQueryParams query);
        Task<ResponseResult> GetByIdAsync(int id);
        Task<ResponseResult> CreateAsync(BookUpsertDto dto);
        Task<ResponseResult> UpdateAsync(int id, BookUpsertDto dto);
        Task<ResponseResult> DeleteAsync(int id);
    }

    public interface IReviewService
    {
        Task<ResponseResult> GetByBookAsync(int bookId);
        Task<ResponseResult> CreateAsync(int bookId, int? userId, CreateReviewDto dto);
        Task<ResponseResult> DeleteAsync(int bookId, int reviewId, int requesterId, bool isAdmin);
    }

    public interface IOrderService
    {
        Task<ResponseResult> CreateAsync(int? userId, CreateOrderDto dto);
        Task<ResponseResult> GetMyOrdersAsync(int userId, int page, int pageSize);
        Task<ResponseResult> GetAllAsync(OrderQueryParams query);
        Task<ResponseResult> GetByIdAsync(int orderId, int requesterId, bool isAdmin);
        Task<ResponseResult> GetByOrderNumberAsync(string orderNumber);
        Task<ResponseResult> CancelAsync(int orderId, int requesterId, bool isAdmin);
        Task<ResponseResult> UpdateStatusAsync(int orderId, UpdateOrderStatusDto dto);
    }

    public interface IAdminService
    {
        Task<ResponseResult> GetDashboardAsync();
        Task<ResponseResult> GetUsersAsync(string? search, int page, int pageSize);
        Task<ResponseResult> GetCustomersAsync(string? search, int page, int pageSize);
    }
}
