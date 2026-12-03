using ObjectVault.CleanArchitecture.Application.Converters;
using System.Text.Json.Serialization;

namespace ObjectVault.CleanArchitecture.Application.Ports.Objects.Models.Add
{
    public record Data
    {
        public short? Year { get; set; }
        
        [JsonConverter(typeof(DecimalJsonConverter))]
        public decimal Price { get; set; }

        [JsonPropertyName("CPU model")]
        public required string CPUModel { get; set; }

        [JsonPropertyName("Hard disk size")]
        public string? HardDiskSize { get; set; }
    }
}
