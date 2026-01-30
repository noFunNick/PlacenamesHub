using Microsoft.AspNetCore.Mvc;
using simpleMapperAPI.Data;
using simpleMapperAPI.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace simpleMapperAPI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        // GET: Display the import form
        [HttpGet]
        public IActionResult ImportData()
        {
            return View();
        }

        // POST: Handle the file upload
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ImportData(IFormFile jsonFile)
        {
            if (jsonFile == null || jsonFile.Length == 0)
            {
                ViewBag.Message = "Please select a JSON file.";
                return View();
            }

            try
            {
                using var reader = new StreamReader(jsonFile.OpenReadStream());
                var jsonContent = await reader.ReadToEndAsync();

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var geoJson = JsonSerializer.Deserialize<GeoJsonRoot>(jsonContent, options);

                if (geoJson?.Features != null)
                {
                    var features = new List<GeographicFeature>();

                    foreach (var feature in geoJson.Features)
                    {
                        var coords = feature.Geometry?.GetPointCoordinates();
                        var props = feature.Properties;

                        if (coords != null && coords.Count >= 2 && props != null)
                        {
                            features.Add(new GeographicFeature
                            {
                                GazId = props.GazId,
                                FeatureName = props.FeatureName ?? string.Empty,
                                Class = props.Class ?? string.Empty,
                                County = props.County ?? string.Empty,
                                State = props.State ?? string.Empty,
                                Map = props.Map ?? string.Empty,
                                Longitude = (float)coords[0],
                                Latitude = (float)coords[1],

                            });
                        }
                    }

                    _context.GeographicFeatures.AddRange(features);
                    await _context.SaveChangesAsync();

                    ViewBag.Message = $"✅ Successfully imported {features.Count} features!";
                }
                else
                {
                    ViewBag.Message = "❌ No features found in the JSON file.";
                }
            }
            catch (JsonException ex)
            {
                ViewBag.Message = $"❌ Invalid JSON format: {ex.Message}";
            }
            catch (Exception ex)
            {
                ViewBag.Message = $"❌ Error importing data: {ex.Message}";
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }

    // JSON Deserialization Classes with [JsonPropertyName] for spaces
    public class GeoJsonRoot
    {
        [JsonPropertyName("type")]
        public string? Type { get; set; }
        
        [JsonPropertyName("features")]
        public List<Feature>? Features { get; set; }
    }

    public class Feature
    {
        [JsonPropertyName("type")]
        public string? Type { get; set; }
        
        [JsonPropertyName("geometry")]
        public Geometry? Geometry { get; set; }
        
        [JsonPropertyName("properties")]
        public Properties? Properties { get; set; }
    }

    public class Geometry
    {
        [JsonPropertyName("type")]
        public string? Type { get; set; }
        
        [JsonPropertyName("coordinates")]
        public JsonElement Coordinates { get; set; }
        
        // Helper method to extract point coordinates only
        public List<double>? GetPointCoordinates()
        {
            if (Coordinates.ValueKind == JsonValueKind.Array)
            {
                var coords = new List<double>();
                foreach (var element in Coordinates.EnumerateArray())
                {
                    if (element.ValueKind == JsonValueKind.Number)
                    {
                        coords.Add(element.GetDouble());
                    }
                    else
                    {
                        // Not a simple point (nested array), skip this feature
                        return null;
                    }
                }
                return coords.Count >= 2 ? coords : null;
            }
            return null;
        }
    }

    public class Properties
    {
        [JsonPropertyName("Gaz ID")]
        public int GazId { get; set; }
        
        [JsonPropertyName("Feature Name")]
        public string? FeatureName { get; set; }
        
        [JsonPropertyName("Class")]
        public string? Class { get; set; }
        
        [JsonPropertyName("County")]
        public string? County { get; set; }
        
        [JsonPropertyName("State")]
        public string? State { get; set; }
        
        [JsonPropertyName("Map")]
        public string? Map { get; set; }
        
        [JsonPropertyName("Bgn Decision Date")]
        public string? BgnDecisionDate { get; set; }
        
        [JsonPropertyName("Entry Date")]
        public string? EntryDate { get; set; }
        
        [JsonPropertyName("Census Code")]
        public string? CensusCode { get; set; }
        
        [JsonPropertyName("Census Classification Code")]
        public string? CensusClassificationCode { get; set; }
        
        [JsonPropertyName("GSA Code")]
        public string? GsaCode { get; set; }
        
        [JsonPropertyName("OPM Code")]
        public string? OpmCode { get; set; }
        
        [JsonPropertyName("County FIPS Code")]
        [JsonConverter(typeof(StringOrIntConverter))]
        public string? CountyFipsCode { get; set; }
        
        [JsonPropertyName("State FIPS Code")]
        [JsonConverter(typeof(StringOrIntConverter))]
        public string? StateFipsCode { get; set; }
    }

    // Custom converter to handle string or int values
    public class StringOrIntConverter : JsonConverter<string?>
    {
        public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return reader.TokenType switch
            {
                JsonTokenType.String => reader.GetString(),
                JsonTokenType.Number => reader.GetInt32().ToString(),
                JsonTokenType.Null => null,
                _ => reader.GetString()
            };
        }

        public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options)
        {
            if (value == null)
                writer.WriteNullValue();
            else
                writer.WriteStringValue(value);
        }
    }
}