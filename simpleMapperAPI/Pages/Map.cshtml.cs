using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using simpleMapperAPI.Data;
using simpleMapperAPI.Models;
using System.Text.Json;

namespace simpleMapperAPI.Pages
{
    public class ValleyMapModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public ValleyMapModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public string FeaturesJson { get; set; } = "[]";

        public async Task OnGetAsync()
        {
            // Increase command timeout to 5 minutes
            _context.Database.SetCommandTimeout(300);
            // Get all geographic features from database
            var features = await _context.GeographicFeatures
                .Where(f=> f.Class.ToLower() == "valley")
                .Select(f => new
                {
                    f.FeatureName,
                    f.Class,
                    f.Longitude,
                    f.Latitude,
                    f.State,
                    f.County
                })
                .ToListAsync();

            // Serialize to JSON for use in JavaScript
            FeaturesJson = JsonSerializer.Serialize(features);
        }
    }
}