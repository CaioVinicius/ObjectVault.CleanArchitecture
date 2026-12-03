namespace ObjectVault.CleanArchitecture.Application.Ports.Objects.Models.Add
{
    public record AddObjectRequest
    {
        public required string Name { get; set; }
        public required Data Data { get; set; }
    }
}
