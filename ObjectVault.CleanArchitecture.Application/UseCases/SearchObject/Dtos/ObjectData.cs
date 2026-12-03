namespace ObjectVault.CleanArchitecture.Application.UseCases.SearchObject.Dtos
{
    public record ObjectData
    {
        public string? Color { get; set; }
        public string? Capacity { get; set; }
        public int? CapacityGB { get; set; }
        public decimal? Price { get; set; }
        public string? Generation { get; set; }
        public int? Year { get; set; }
        public string? CPUModel { get; set; }
        public string? HardDiskSize { get; set; }
        public string? StrapColour { get; set; }
        public string? CaseSize { get; set; }
        public string? Description { get; set; }
        public decimal? ScreenSize { get; set; }
    }
}
