using DeptCorrespondenceSystem.Data;
using DeptCorrespondenceSystem.Models;
using DeptCorrespondenceSystem.Repositories;
using DeptCorrespondenceSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeptCorrespondenceSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StaffUploadsController : ControllerBase
    {
        private readonly StaffUploadService _service;
        private readonly IWebHostEnvironment _env;

        public StaffUploadsController(AppDbContext context, IWebHostEnvironment env)
        {
            var repo = new StaffUploadRepository(context);
            _service = new StaffUploadService(repo);
            _env = env;
        }

        // ✅ Upload or Replace File
        [HttpPost]
        [Authorize(Roles = "Staff")]
        [ApiExplorerSettings(IgnoreApi = true)]
        
        public async Task<IActionResult> Upload([FromForm] IFormFile file, [FromForm] string letterType, [FromForm] int letterId, [FromForm] int userId)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "File is required" });

            var allowed = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
            var ext = Path.GetExtension(file.FileName).ToLower();
            if (!allowed.Contains(ext))
                return BadRequest(new { message = "Only PDF and Image files are allowed" });

            // Save file locally (later -> Azure Blob)
            var uploadsPath = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads");
            if (!Directory.Exists(uploadsPath))
                Directory.CreateDirectory(uploadsPath);

            var fileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploadsPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var upload = new StaffUpload
            {
                LetterType = letterType,
                LetterId = letterId,
                UploadedBy = userId,
                FileUrl = $"/uploads/{fileName}"
            };

            _service.UploadOrReplace(upload);

            return Ok(new { message = "File uploaded successfully", fileUrl = upload.FileUrl });
        }

        // ✅ Get uploaded file info
        [HttpGet("{letterType}/{letterId}/{userId}")]
        [Authorize(Roles = "Staff")]
        public IActionResult GetUpload(string letterType, int letterId, int userId)
        {
            var upload = _service.GetByLetter(letterType, letterId, userId);
            if (upload == null)
                return NotFound(new { message = "No file uploaded yet" });

            return Ok(upload);
        }
    }
}
