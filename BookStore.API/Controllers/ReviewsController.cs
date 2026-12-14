using BookStore.API.Extensions;
using BookStore.Application.Dtos;
using BookStore.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.API.Controllers
{
    [ApiController]
    [Route("api/books/{bookId:int}/reviews")]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetByBook(int bookId)
        {
            var result = await _reviewService.GetByBookAsync(bookId);
            return StatusCode(result.Code, result);
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Create(int bookId, [FromBody] CreateReviewDto dto)
        {
            int? userId = User.Identity?.IsAuthenticated == true ? User.GetUserId() : null;
            if (userId == 0) userId = null;

            var result = await _reviewService.CreateAsync(bookId, userId, dto);
            return StatusCode(result.Code, result);
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int bookId, int id)
        {
            var result = await _reviewService.DeleteAsync(bookId, id, User.GetUserId(), User.IsAdmin());
            return StatusCode(result.Code, result);
        }
    }
}
