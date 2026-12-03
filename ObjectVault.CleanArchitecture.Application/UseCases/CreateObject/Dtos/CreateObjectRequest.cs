using FluentResults;
using MediatR;

namespace ObjectVault.CleanArchitecture.Application.UseCases.CreateObject.Dtos
{
    public record CreateObjectRequest : IRequest<Result<CreateObjectResponse>>
    {
        public required string Name { get; set; }
        public required CreateObjectData Data { get; set; }

    }
}
