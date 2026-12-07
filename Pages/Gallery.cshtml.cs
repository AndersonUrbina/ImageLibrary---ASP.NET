using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using ImageLibrary.Models;

namespace ImageLibrary.Pages
{
    public class GalleryModel : PageModel
    {
        private readonly IWebHostEnvironment _env;
        public List<ImageRecord> Images { get; set; } = new();

        public GalleryModel(IWebHostEnvironment env)
        {
            _env = env;
        }

        public void OnGet()
        {
            var jsonPath = Path.Combine(_env.ContentRootPath, "data", "images.json");
            if (System.IO.File.Exists(jsonPath))
            {
                var json = System.IO.File.ReadAllText(jsonPath);
                Images = JsonSerializer.Deserialize<List<ImageRecord>>(json) ?? new List<ImageRecord>();
            }
        }
    }
}