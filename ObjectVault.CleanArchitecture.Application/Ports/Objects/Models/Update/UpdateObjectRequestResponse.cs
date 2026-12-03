namespace ObjectVault.CleanArchitecture.Application.Ports.Objects.Models.Update
{
    public record UpdateObjectRequestResponse
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public required Data Data { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
