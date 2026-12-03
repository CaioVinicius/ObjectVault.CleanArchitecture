using ObjectVault.CleanArchitecture.Application.UseCases.UpdateObject.Dtos;

namespace ObjectVault.CleanArchitecture.Api.Models
{
    public record UpdateObjectModel
    {
        public required string Name { get; set; }
        public required UpdateObjectData Data { get; set; }
    }
}
