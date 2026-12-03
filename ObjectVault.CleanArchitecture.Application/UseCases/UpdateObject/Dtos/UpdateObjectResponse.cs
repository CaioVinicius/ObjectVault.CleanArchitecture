namespace ObjectVault.CleanArchitecture.Application.UseCases.UpdateObject.Dtos
{
    public record UpdateObjectResponse
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public required UpdateObjectData Data { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
