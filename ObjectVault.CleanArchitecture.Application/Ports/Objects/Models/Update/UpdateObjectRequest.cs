namespace ObjectVault.CleanArchitecture.Application.Ports.Objects.Models.Update
{
    public record UpdateObjectRequest
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public required Data Data { get; set; }
    }
}
