using AutoMapper;

namespace ObjectVault.CleanArchitecture.Application.MapperProfiles
{
    public class UpdateObjectMappingProfile : Profile
    {
        public UpdateObjectMappingProfile()
        {
            CreateMap<UseCases.UpdateObject.Dtos.UpdateObjectRequest, Ports.Objects.Models.Update.UpdateObjectRequest>();

            CreateMap<Ports.Objects.Models.Update.UpdateObjectRequestResponse, UseCases.UpdateObject.Dtos.UpdateObjectResponse>();

            CreateMap<Ports.Objects.Models.Update.Data, UseCases.UpdateObject.Dtos.UpdateObjectData>();

            CreateMap<ObjectVault.CleanArchitecture.Application.UseCases.UpdateObject.Dtos.UpdateObjectData, Ports.Objects.Models.Update.Data>();
        }
    }
}
