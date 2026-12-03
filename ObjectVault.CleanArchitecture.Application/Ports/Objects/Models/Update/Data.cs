using System.Text.Json.Serialization;

namespace ObjectVault.CleanArchitecture.Application.Ports.Objects.Models.Update
{
    public record Data
    {
        public int? Year { get; set; }
        public decimal? Price { get; set; }
        [JsonPropertyName("CPU model")]
        public string? CPUModel { get; set; }

        [JsonPropertyName("Hard disk size")]
        public string? HardDiskSize { get; set; }
        public string? Color { get; set; }
    }
}
