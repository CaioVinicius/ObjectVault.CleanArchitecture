namespace ObjectVault.CleanArchitecture.Application.Ports.Objects.Models.Get
{
    public record Object
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public ObjectData? Data { get; set; }
    }
}
