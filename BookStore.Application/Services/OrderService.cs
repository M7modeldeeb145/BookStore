using AutoMapper;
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
    public class OrderService : IOrderService
    {
        private const decimal FreeShippingThreshold = 500m;
        private const decimal FlatShippingFee = 50m;

        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateOrderDto> _validator;

        public OrderService(IUnitOfWork uow, IMapper mapper, IValidator<CreateOrderDto> validator)
        {
            _uow = uow;
            _mapper = mapper;
            _validator = validator;
        }

        public async Task<ResponseResult> CreateAsync(int? userId, CreateOrderDto dto)
        {
            var validation = await _validator.ValidateAsync(dto);
            if (!validation.IsValid) return ResponseResult.Invalid(validation);

            // Collapse duplicate book IDs if sent
            var groupedItems = dto.Items
                .GroupBy(i => i.BookId)
                .Select(g => new { BookId = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .ToList();

            var bookIds = groupedItems.Select(x => x.BookId).ToList();
            var books = await _uow.Repository<Book>().Query()
                .Where(b => bookIds.Contains(b.Id))
                .ToListAsync();

            var bookMap = books.ToDictionary(b => b.Id);

            foreach (var item in groupedItems)
            {
                if (!bookMap.TryGetValue(item.BookId, out var book))
                    return ResponseResult.NotFound($"Book with ID {item.BookId} was not found");

                if (book.StockQuantity < item.Quantity)
                    return ResponseResult.Fail(400,
                        $"Insufficient stock for '{book.Title}'. Available: {book.StockQuantity}, requested: {item.Quantity}.",
                        $"الكمية المتوفرة غير كافية لكتاب '{book.Title}'");
            }

            var orderItems = new List<OrderItem>();
            decimal subtotal = 0m;

            foreach (var item in groupedItems)
            {
                var book = bookMap[item.BookId];
                var unitPrice = book.FinalPrice;
                var lineTotal = unitPrice * item.Quantity;
                subtotal += lineTotal;

                book.StockQuantity -= item.Quantity;
                _uow.Repository<Book>().Update(book);

                orderItems.Add(new OrderItem
                {
                    BookId = book.Id,
                    BookTitle = book.Title,
                    CoverImageUrl = book.CoverImageUrl,
                    UnitPrice = unitPrice,
                    Quantity = item.Quantity,
                    LineTotal = lineTotal,
                    CreatedAt = DateTime.UtcNow
                });
            }

            var shippingFee = subtotal >= FreeShippingThreshold ? 0m : FlatShippingFee;
            var total = subtotal + shippingFee;

            var order = new Order
            {
                OrderNumber = GenerateOrderNumber(),
                UserId = userId,
                CustomerEmail = string.IsNullOrWhiteSpace(dto.CustomerEmail) ? null : dto.CustomerEmail.Trim().ToLowerInvariant(),
                Status = OrderStatus.Pending,
                PaymentMethod = PaymentMethod.CashOnDelivery,
                PaymentStatus = PaymentStatus.Pending,
                Subtotal = subtotal,
                ShippingFee = shippingFee,
                Total = total,
                ShippingFullName = dto.ShippingAddress.FullName.Trim(),
                ShippingPhoneNumber = dto.ShippingAddress.PhoneNumber.Trim(),
                ShippingAddressLine = dto.ShippingAddress.AddressLine.Trim(),
                ShippingCity = dto.ShippingAddress.City.Trim(),
                ShippingCountry = dto.ShippingAddress.Country.Trim(),
                ShippingPostalCode = string.IsNullOrWhiteSpace(dto.ShippingAddress.PostalCode) ? null : dto.ShippingAddress.PostalCode.Trim(),
                Notes = string.IsNullOrWhiteSpace(dto.Notes) ? null : dto.Notes.Trim(),
                Items = orderItems
            };

            // Save or update customer contact details for store follow-up
            var normalizedPhone = order.ShippingPhoneNumber.Trim();
            var contact = await _uow.Repository<CustomerContact>()
                .GetAsync(c => c.PhoneNumber == normalizedPhone);

            if (contact == null)
            {
                contact = new CustomerContact
                {
                    FullName = order.ShippingFullName,
                    PhoneNumber = normalizedPhone,
                    Email = order.CustomerEmail,
                    AddressLine = order.ShippingAddressLine,
                    City = order.ShippingCity,
                    Country = order.ShippingCountry,
                    PostalCode = order.ShippingPostalCode,
                    OrdersCount = 1,
                    TotalSpent = order.Total,
                    LastOrderAt = DateTime.UtcNow
                };
                await _uow.Repository<CustomerContact>().CreateAsync(contact);
            }
            else
            {
                contact.FullName = order.ShippingFullName;
                if (!string.IsNullOrWhiteSpace(order.CustomerEmail))
                    contact.Email = order.CustomerEmail;
                contact.AddressLine = order.ShippingAddressLine;
                contact.City = order.ShippingCity;
                contact.Country = order.ShippingCountry;
                contact.PostalCode = order.ShippingPostalCode;
                contact.OrdersCount += 1;
                contact.TotalSpent += order.Total;
                contact.LastOrderAt = DateTime.UtcNow;
                _uow.Repository<CustomerContact>().Update(contact);
            }

            try
            {
                await _uow.Repository<Order>().CreateAsync(order);
                await _uow.SaveAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return ResponseResult.Fail(409,
                    "Book stock changed while placing your order. Please review your cart and try again.",
                    "تغيرت الكمية المتوفرة أثناء إنشاء الطلب. يرجى المحاولة مرة أخرى.");
            }

            var created = await LoadOrderDtoAsync(order.Id);
            return ResponseResult.Created(created, "Order placed successfully", "تم إنشاء الطلب بنجاح");
        }

        public async Task<ResponseResult> GetMyOrdersAsync(int userId, int page, int pageSize)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 50);

            var query = _uow.Repository<Order>().Query()
                .AsNoTracking()
                .Where(o => o.UserId == userId);

            var totalCount = await query.CountAsync();

            var orders = await query
                .Include(o => o.User)
                .Include(o => o.Items)
                .OrderByDescending(o => o.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var dtos = _mapper.Map<List<OrderDto>>(orders);
            return ResponseResult.Paged(new PagedList<OrderDto> { Items = dtos, TotalCount = totalCount }, "Orders retrieved successfully");
        }

        public async Task<ResponseResult> GetAllAsync(OrderQueryParams queryParams)
        {
            var page = Math.Max(1, queryParams.Page);
            var pageSize = Math.Clamp(queryParams.PageSize, 1, 100);

            var query = _uow.Repository<Order>().Query()
                .AsNoTracking()
                .Include(o => o.User)
                .Include(o => o.Items)
                .AsQueryable();

            if (queryParams.Status.HasValue)
                query = query.Where(o => o.Status == queryParams.Status.Value);

            if (!string.IsNullOrWhiteSpace(queryParams.Search))
            {
                var term = queryParams.Search.Trim().ToLower();
                query = query.Where(o =>
                    o.OrderNumber.ToLower().Contains(term) ||
                    o.ShippingFullName.ToLower().Contains(term) ||
                    o.ShippingPhoneNumber.Contains(term) ||
                    (o.CustomerEmail != null && o.CustomerEmail.ToLower().Contains(term)) ||
                    (o.User != null && (o.User.FullName.ToLower().Contains(term) || o.User.Email.ToLower().Contains(term))));
            }

            var totalCount = await query.CountAsync();

            var orders = await query
                .OrderByDescending(o => o.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var dtos = _mapper.Map<List<OrderDto>>(orders);
            return ResponseResult.Paged(new PagedList<OrderDto> { Items = dtos, TotalCount = totalCount }, "Orders retrieved successfully");
        }

        public async Task<ResponseResult> GetByIdAsync(int orderId, int requesterId, bool isAdmin)
        {
            var order = await _uow.Repository<Order>().Query()
                .AsNoTracking()
                .Include(o => o.User)
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return ResponseResult.NotFound("Order not found", "الطلب غير موجود");

            if (!isAdmin && order.UserId != requesterId)
                return ResponseResult.Forbidden("You do not have access to this order");

            return ResponseResult.Success(_mapper.Map<OrderDto>(order), "Order retrieved successfully");
        }

        public async Task<ResponseResult> GetByOrderNumberAsync(string orderNumber)
        {
            if (string.IsNullOrWhiteSpace(orderNumber))
                return ResponseResult.NotFound("Order not found", "الطلب غير موجود");

            var normalized = orderNumber.Trim().ToUpperInvariant();
            var order = await _uow.Repository<Order>().Query()
                .AsNoTracking()
                .Include(o => o.User)
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.OrderNumber.ToUpper() == normalized);

            if (order == null)
                return ResponseResult.NotFound("Order not found", "الطلب غير موجود");

            return ResponseResult.Success(_mapper.Map<OrderDto>(order), "Order retrieved successfully");
        }

        public async Task<ResponseResult> CancelAsync(int orderId, int requesterId, bool isAdmin)
        {
            var order = await _uow.Repository<Order>().Query()
                .Include(o => o.User)
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return ResponseResult.NotFound("Order not found", "الطلب غير موجود");

            if (!isAdmin && order.UserId != requesterId)
                return ResponseResult.Forbidden("You do not have permission to cancel this order");

            if (order.Status == OrderStatus.Cancelled)
                return ResponseResult.Fail(400, "Order is already cancelled", "تم إلغاء الطلب بالفعل");

            if (order.Status == OrderStatus.Delivered)
                return ResponseResult.Fail(400, "Delivered orders cannot be cancelled", "لا يمكن إلغاء طلب تم توصيله");

            if (!isAdmin && order.Status != OrderStatus.Pending)
                return ResponseResult.Fail(400, "Only pending orders can be cancelled", "يمكن إلغاء الطلبات قيد الانتظار فقط");

            await RestoreStockAsync(order);

            order.Status = OrderStatus.Cancelled;
            if (order.PaymentStatus == PaymentStatus.Paid)
                order.PaymentStatus = PaymentStatus.Refunded;

            _uow.Repository<Order>().Update(order);
            await _uow.SaveAsync();

            return ResponseResult.Success(_mapper.Map<OrderDto>(order), "Order cancelled successfully", "تم إلغاء الطلب بنجاح");
        }

        public async Task<ResponseResult> UpdateStatusAsync(int orderId, UpdateOrderStatusDto dto)
        {
            var order = await _uow.Repository<Order>().Query()
                .Include(o => o.User)
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return ResponseResult.NotFound("Order not found", "الطلب غير موجود");

            if (order.Status == dto.Status)
                return ResponseResult.Success(_mapper.Map<OrderDto>(order), "Order status unchanged");

            if (order.Status == OrderStatus.Cancelled)
                return ResponseResult.Fail(400, "Cancelled orders cannot change status", "لا يمكن تغيير حالة طلب ملغي");

            if (dto.Status == OrderStatus.Cancelled)
            {
                if (order.Status == OrderStatus.Delivered)
                    return ResponseResult.Fail(400, "Delivered orders cannot be cancelled", "لا يمكن إلغاء طلب تم توصيله");

                await RestoreStockAsync(order);
                if (order.PaymentStatus == PaymentStatus.Paid)
                    order.PaymentStatus = PaymentStatus.Refunded;
            }
            else if (dto.Status == OrderStatus.Delivered && order.PaymentMethod == PaymentMethod.CashOnDelivery)
            {
                order.PaymentStatus = PaymentStatus.Paid;
            }

            order.Status = dto.Status;
            _uow.Repository<Order>().Update(order);
            await _uow.SaveAsync();

            return ResponseResult.Success(_mapper.Map<OrderDto>(order), "Order status updated successfully", "تم تحديث حالة الطلب بنجاح");
        }

        private async Task RestoreStockAsync(Order order)
        {
            var bookIds = order.Items.Select(i => i.BookId).Distinct().ToList();
            var books = await _uow.Repository<Book>().Query(includeDeleted: true)
                .Where(b => bookIds.Contains(b.Id))
                .ToListAsync();

            var map = books.ToDictionary(b => b.Id);
            foreach (var item in order.Items)
            {
                if (map.TryGetValue(item.BookId, out var book))
                {
                    book.StockQuantity += item.Quantity;
                    _uow.Repository<Book>().Update(book);
                }
            }
        }

        private async Task<OrderDto> LoadOrderDtoAsync(int orderId)
        {
            var order = await _uow.Repository<Order>().Query()
                .AsNoTracking()
                .Include(o => o.User)
                .Include(o => o.Items)
                .FirstAsync(o => o.Id == orderId);

            return _mapper.Map<OrderDto>(order);
        }

        private static string GenerateOrderNumber()
        {
            var randomPart = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
            return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{randomPart}";
        }
    }
}
