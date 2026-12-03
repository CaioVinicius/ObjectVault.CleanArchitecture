using ObjectVault.CleanArchitecture.Application.Converters;
using System.Text.Json.Serialization;

namespace ObjectVault.CleanArchitecture.Application.Ports.Objects.Models.Get
{
    public record ObjectData
    {
        public string? Color { get; set; }
        public string? Capacity { get; set; }
        
        [JsonPropertyName("capacity GB")]
        public int? CapacityGB { get; set; }

        [JsonConverter(typeof(DecimalNullableJsonConverter))]
        public decimal? Price { get; set; }
        public string? Generation { get; set; }
        public int? Year { get; set; }
        
        [JsonPropertyName("CPU model")]
        public string? CPUModel { get; set; }
        
        [JsonPropertyName("Hard disk size")]
        public string? HardDiskSize { get; set; }

        [JsonPropertyName("Strap Colour")]
        public string? StrapColour { get; set; }
        
        [JsonPropertyName("Case Size")]
        public string? CaseSize { get; set; }
        public string? Description { get; set; }

        [JsonPropertyName("Screen size")]
        [JsonConverter(typeof(DecimalNullableJsonConverter))]
        public decimal? ScreenSize { get; set; }
    }
}
