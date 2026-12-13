using AutoMapper;
using BookStore.Application.Dtos;
using BookStore.Application.IServices;
using BookStore.Application.Shared;
using BookStore.Domain.Entities;
using BookStore.Domain.Enums;
using BookStore.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Application.Services
{
    public class AdminService : IAdminService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public AdminService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<ResponseResult> GetDashboardAsync()
        {
            var ordersQuery = _uow.Repository<Order>().Query().AsNoTracking();

            var totalRevenue = await ordersQuery
                .Where(o => o.Status != OrderStatus.Cancelled)
                .SumAsync(o => (decimal?)o.Total) ?? 0m;

            var totalOrders = await ordersQuery.CountAsync();
            var pendingOrders = await ordersQuery.CountAsync(o => o.Status == OrderStatus.Pending);
            var totalCustomers = await _uow.Repository<CustomerContact>().CountAsync();
            var totalBooks = await _uow.Repository<Book>().CountAsync();

            var lowStockBooks = await _uow.Repository<Book>().Query()
                .AsNoTracking()
                .Where(b => b.StockQuantity <= 5)
                .OrderBy(b => b.StockQuantity)
                .ThenBy(b => b.Title)
                .Take(10)
                .Select(BookService.ProjectToDto)
                .ToListAsync();

            var recentOrdersRaw = await ordersQuery
                .Include(o => o.User)
                .Include(o => o.Items)
                .OrderByDescending(o => o.CreatedAt)
                .Take(5)
                .ToListAsync();

            var topSellingBooks = await _uow.Repository<OrderItem>().Query()
                .AsNoTracking()
                .Where(oi => oi.Order != null && !oi.Order.IsDeleted && oi.Order.Status != OrderStatus.Cancelled)
                .GroupBy(oi => new { oi.BookId, oi.BookTitle, oi.CoverImageUrl })
                .Select(g => new TopSellingBookDto
                {
                    BookId = g.Key.BookId,
                    Title = g.Key.BookTitle,
                    CoverImageUrl = g.Key.CoverImageUrl,
                    QuantitySold = g.Sum(x => x.Quantity),
                    Revenue = g.Sum(x => x.LineTotal)
                })
                .OrderByDescending(x => x.QuantitySold)
                .Take(5)
                .ToListAsync();

            var dashboard = new DashboardDto
            {
                TotalRevenue = totalRevenue,
                TotalOrders = totalOrders,
                PendingOrders = pendingOrders,
                TotalCustomers = totalCustomers,
                TotalBooks = totalBooks,
                LowStockBooks = lowStockBooks,
                RecentOrders = _mapper.Map<List<OrderDto>>(recentOrdersRaw),
                TopSellingBooks = topSellingBooks
            };

            return ResponseResult.Success(dashboard, "Dashboard data retrieved successfully");
        }

        public async Task<ResponseResult> GetUsersAsync(string? search, int page, int pageSize)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var query = _uow.Repository<User>().Query().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(u =>
                    u.FullName.ToLower().Contains(term) ||
                    u.Email.ToLower().Contains(term) ||
                    (u.PhoneNumber != null && u.PhoneNumber.Contains(term)));
            }

            var totalCount = await query.CountAsync();

            var users = await query
                .OrderByDescending(u => u.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var dtos = _mapper.Map<List<UserDto>>(users);
            return ResponseResult.Paged(new PagedList<UserDto> { Items = dtos, TotalCount = totalCount }, "Users retrieved successfully");
        }

        public async Task<ResponseResult> GetCustomersAsync(string? search, int page, int pageSize)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var query = _uow.Repository<CustomerContact>().Query().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(c =>
                    c.FullName.ToLower().Contains(term) ||
                    c.PhoneNumber.Contains(term) ||
                    (c.Email != null && c.Email.ToLower().Contains(term)) ||
                    c.City.ToLower().Contains(term) ||
                    c.AddressLine.ToLower().Contains(term));
            }

            var totalCount = await query.CountAsync();

            var contacts = await query
                .OrderByDescending(c => c.LastOrderAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var dtos = _mapper.Map<List<CustomerContactDto>>(contacts);
            return ResponseResult.Paged(new PagedList<CustomerContactDto> { Items = dtos, TotalCount = totalCount }, "Customer contacts retrieved successfully");
        }
    }
}
