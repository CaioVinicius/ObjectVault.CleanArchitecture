namespace ObjectVault.CleanArchitecture.Application.UseCases.CreateObject.Dtos
{
    public record CreateObjectData
    {
        public short? Year { get; set; }
        public decimal Price { get; set; }
        public required string CPUModel { get; set; }
        public string? HardDiskSize { get; set; }
    }
}
