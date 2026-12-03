using AutoMapper;

namespace ObjectVault.CleanArchitecture.Application.MapperProfiles
{
    public class ListObjectsMappingProfile : Profile
    {
        public ListObjectsMappingProfile()
        {
            CreateMap<Ports.Objects.Models.Get.Object, UseCases.SearchObject.Dtos.Object>();
            CreateMap<Ports.Objects.Models.Get.ObjectData, UseCases.SearchObject.Dtos.ObjectData>();
        }
    }
}
