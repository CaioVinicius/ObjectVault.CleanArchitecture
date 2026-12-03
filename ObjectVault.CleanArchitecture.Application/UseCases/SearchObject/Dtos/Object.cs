namespace ObjectVault.CleanArchitecture.Application.UseCases.SearchObject.Dtos
{
    public record Object
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public ObjectData? Data { get; set; }
    }
}
