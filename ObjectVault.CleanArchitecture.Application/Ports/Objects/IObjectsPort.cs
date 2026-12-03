namespace ObjectVault.CleanArchitecture.Application.Ports.Objects
{
    using ObjectVault.CleanArchitecture.Application.Ports.Objects.Models.Add;
    using ObjectVault.CleanArchitecture.Application.Ports.Objects.Models.Delete;
    using ObjectVault.CleanArchitecture.Application.Ports.Objects.Models.Update;
    using FluentResults;
    using ObjectModel = Models.Get.Object;
    public interface IObjectsPort
    {
        Task<Result<ObjectModel?>> GetById(string id, CancellationToken cancellationToken);
        Task<Result<List<ObjectModel>>> ListAll(CancellationToken cancellationToken);
        Task<Result<AddObjectResponse>> Add(AddObjectRequest request, CancellationToken cancellationToken);
        Task<Result<UpdateObjectRequestResponse>> Update(UpdateObjectRequest request, CancellationToken cancellationToken);
        Task<Result<DeleteObjectResponse>> Delete(string id, CancellationToken cancellationToken);
    }
}
