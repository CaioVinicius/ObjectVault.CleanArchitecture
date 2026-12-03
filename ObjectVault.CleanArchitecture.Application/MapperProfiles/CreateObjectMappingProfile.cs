using AutoMapper;
using ObjectVault.CleanArchitecture.Application.Ports.Objects.Models.Add;
using ObjectVault.CleanArchitecture.Application.UseCases.CreateObject.Dtos;

namespace ObjectVault.CleanArchitecture.Application.MapperProfiles
{
    public class CreateObjectMappingProfile : Profile
    {
        public CreateObjectMappingProfile()
        {
            CreateMap<CreateObjectRequest, AddObjectRequest>();

            CreateMap<UseCases.CreateObject.Dtos.CreateObjectData, Ports.Objects.Models.Add.Data>();

            CreateMap<AddObjectResponse, CreateObjectResponse>();

            CreateMap<Ports.Objects.Models.Add.Data, UseCases.CreateObject.Dtos.CreateObjectData>();
        }
    }
}
