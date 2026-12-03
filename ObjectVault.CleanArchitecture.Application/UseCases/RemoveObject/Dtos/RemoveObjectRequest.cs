using FluentResults;
using MediatR;

namespace ObjectVault.CleanArchitecture.Application.UseCases.RemoveObject.Dtos
{
    public record RemoveObjectRequest: IRequest<Result<RemoveObjectResponse>>
    {
        public RemoveObjectRequest(string id)
        {
            Id = id;
        }

        public string Id { get; set; }
    }
}
