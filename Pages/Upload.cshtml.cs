using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using ImageLibrary.Models;

namespace ImageLibrary.Pages
{
    public class UploadModel : PageModel
    {
        private readonly IWebHostEnvironment _env;

        public UploadModel(IWebHostEnvironment env)
        {
            _env = env;
        }

        [BindProperty]
        public string Title { get; set; }

        [BindProperty]
        public IFormFile UploadFile { get; set; }

        public string Message { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (UploadFile == null || UploadFile.Length == 0)
            {
                Message = "Please select a file.";
                return Page();
            }

            if (UploadFile.Length > 2 * 1024 * 1024)
            {
                Message = "File too large (max 2MB).";
                return Page();
            }

            var ext = Path.GetExtension(UploadFile.FileName).ToLowerInvariant();
            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
            {
                Message = "Only .jpg, .jpeg, and .png file formats are allowed.";
                return Page();
            }

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var safeFileName = Guid.NewGuid().ToString() + ext;
            var filePath = Path.Combine(uploadsFolder, safeFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await UploadFile.CopyToAsync(stream);
            }

            var jsonPath = Path.Combine(_env.ContentRootPath, "data", "images.json");
            Directory.CreateDirectory(Path.GetDirectoryName(jsonPath));

            List<ImageRecord> images;
            if (System.IO.File.Exists(jsonPath))
            {
                var existingJson = await System.IO.File.ReadAllTextAsync(jsonPath);
                images = JsonSerializer.Deserialize<List<ImageRecord>>(existingJson) ?? new List<ImageRecord>();
            }
            else
            {
                images = new List<ImageRecord>();
            }

            images.Add(new ImageRecord { FileName = safeFileName, Title = Title });

            await System.IO.File.WriteAllTextAsync(jsonPath, JsonSerializer.Serialize(images));

            Message = "Upload successful!";
            return Page();
        }
    }
}