namespace ObjectVault.CleanArchitecture.Application.Ports.Objects.Models.Add
{
    public record AddObjectResponse
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public required DateTime CreatedAt { get; set; }
        public required Data Data { get; set; }
    }
}
