using AutoMapper;
using ObjectModelFromApi = ObjectVault.CleanArchitecture.Application.Ports.Objects.Models.Get.Object;
using UseCaseObjectModel = ObjectVault.CleanArchitecture.Application.UseCases.SearchObject.Dtos.Object;

namespace ObjectVault.CleanArchitecture.Application.MapperProfiles
{
    public class ObjectMappingProfile : Profile
    {
        public ObjectMappingProfile()
        {
            CreateMap<ObjectModelFromApi, UseCaseObjectModel>();
        }
    }
}