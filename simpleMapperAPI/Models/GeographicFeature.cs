namespace simpleMapperAPI.Models
{
    public class GeographicFeature
    {
        public int Id { get; set; }
        public int GazId { get; set; }
        public string FeatureName { get; set; } = string.Empty;
        public string Class { get; set; } = string.Empty;
        public string County { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Map { get; set; } = string.Empty;
        public float Latitude { get; set; }
        public float Longitude { get; set; }
    }
}
