using System.Text.Json.Serialization;

namespace ConsumerDbzPlanet.Models
{
    public class Planet
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("isDestroyed")]
        public bool IsDestroyed { get; set; }

        [JsonPropertyName("image")]
        public string? Image { get; set; }
    }
}
