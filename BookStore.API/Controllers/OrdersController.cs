using BookStore.API.Extensions;
using BookStore.Application.Dtos;
using BookStore.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // Guests and authenticated users can place orders directly (Cash on Delivery)
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
        {
            int? userId = User.Identity?.IsAuthenticated == true ? User.GetUserId() : null;
            if (userId == 0) userId = null;

            var result = await _orderService.CreateAsync(userId, dto);
            return StatusCode(result.Code, result);
        }

        // Allow guest order confirmation / lookup by order number
        [AllowAnonymous]
        [HttpGet("track/{orderNumber}")]
        public async Task<IActionResult> Track(string orderNumber)
        {
            var result = await _orderService.GetByOrderNumberAsync(orderNumber);
            return StatusCode(result.Code, result);
        }

        [Authorize]
        [HttpGet("my")]
        public async Task<IActionResult> GetMyOrders([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _orderService.GetMyOrdersAsync(User.GetUserId(), page, pageSize);
            return StatusCode(result.Code, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] OrderQueryParams query)
        {
            var result = await _orderService.GetAllAsync(query);
            return StatusCode(result.Code, result);
        }

        [Authorize]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _orderService.GetByIdAsync(id, User.GetUserId(), User.IsAdmin());
            return StatusCode(result.Code, result);
        }

        [Authorize]
        [HttpPost("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _orderService.CancelAsync(id, User.GetUserId(), User.IsAdmin());
            return StatusCode(result.Code, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateOrderStatusDto dto)
        {
            var result = await _orderService.UpdateStatusAsync(id, dto);
            return StatusCode(result.Code, result);
        }
    }
}
