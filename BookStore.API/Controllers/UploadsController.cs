using BookStore.Application.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UploadsController : ControllerBase
    {
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".webp", ".gif", ".svg"
        };
        private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB per image
        private const int MaxBatchFiles = 10;

        private readonly IWebHostEnvironment _env;

        public UploadsController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [HttpPost("image")]
        [RequestSizeLimit(MaxFileSizeBytes)]
        public async Task<IActionResult> UploadImage(IFormFile? file)
        {
            var validationError = ValidateFile(file);
            if (validationError != null) return StatusCode(validationError.Code, validationError);

            var url = await SaveFileAsync(file!);
            var res = ResponseResult.Created(new { url }, "Image uploaded successfully", "تم رفع الصورة بنجاح");
            return StatusCode(res.Code, res);
        }

        [HttpPost("images")]
        [RequestSizeLimit(MaxFileSizeBytes * MaxBatchFiles)]
        public async Task<IActionResult> UploadImages([FromForm] List<IFormFile>? files)
        {
            if (files == null || files.Count == 0)
            {
                var err = ResponseResult.Fail(400, "No image files provided", "لم يتم إرفاق أي صور");
                return StatusCode(err.Code, err);
            }

            if (files.Count > MaxBatchFiles)
            {
                var err = ResponseResult.Fail(400, $"You can upload at most {MaxBatchFiles} images at once", $"يمكن رفع {MaxBatchFiles} صور كحد أقصى في المرة الواحدة");
                return StatusCode(err.Code, err);
            }

            foreach (var file in files)
            {
                var validationError = ValidateFile(file);
                if (validationError != null) return StatusCode(validationError.Code, validationError);
            }

            var urls = new List<string>(files.Count);
            foreach (var file in files)
            {
                urls.Add(await SaveFileAsync(file));
            }

            var res = ResponseResult.Created(new { urls }, "Images uploaded successfully", "تم رفع الصور بنجاح");
            return StatusCode(res.Code, res);
        }

        private static ResponseResult? ValidateFile(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return ResponseResult.Fail(400, "No image file provided", "لم يتم إرفاق صورة");

            if (file.Length > MaxFileSizeBytes)
                return ResponseResult.Fail(400, "Each image must not exceed 5 MB", "يجب ألا يتجاوز حجم كل صورة 5 ميجابايت");

            var ext = Path.GetExtension(file.FileName);
            if (string.IsNullOrEmpty(ext) || !AllowedExtensions.Contains(ext))
                return ResponseResult.Fail(400, "Only JPG, PNG, WebP, GIF, and SVG images are allowed", "صيغة الصورة غير مدعومة");

            return null;
        }

        private async Task<string> SaveFileAsync(IFormFile file)
        {
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
            var targetDir = Path.Combine(webRoot, "uploads", "books");
            Directory.CreateDirectory(targetDir);

            var fileName = $"{Guid.NewGuid():N}{ext}";
            var filePath = Path.Combine(targetDir, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/books/{fileName}";
        }
    }
}
