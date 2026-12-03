namespace ObjectVault.CleanArchitecture.Application.UseCases.UpdateObject.Dtos
{
    public record UpdateObjectData
    {
        public int? Year { get; set; }
        public decimal Price { get; set; }
        public required string CPUModel { get; set; }
        public string? HardDiskSize { get; set; }
        public string? Color { get; set; }
    }
}
