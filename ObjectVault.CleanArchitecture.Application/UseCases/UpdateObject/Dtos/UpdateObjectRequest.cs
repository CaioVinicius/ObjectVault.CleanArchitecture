using FluentResults;
using MediatR;

namespace ObjectVault.CleanArchitecture.Application.UseCases.UpdateObject.Dtos
{
    public class UpdateObjectRequest : IRequest<Result<UpdateObjectResponse>>
    {
        public UpdateObjectRequest(string id, string name, UpdateObjectData data)
        {
            Id = id;
            Name = name;
            Data = data;
        }

        public string Id { get; set; }
        public string Name { get; set; }
        public UpdateObjectData Data { get; set; }
    }
}
