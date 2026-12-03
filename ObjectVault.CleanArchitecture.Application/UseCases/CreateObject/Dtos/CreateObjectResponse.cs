namespace ObjectVault.CleanArchitecture.Application.UseCases.CreateObject.Dtos
{
    public record CreateObjectResponse
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public required DateTime CreatedAt { get; set; }
        public required CreateObjectData Data { get; set; }
    }
}
