using FluentResults;
using MediatR;

namespace ObjectVault.CleanArchitecture.Application.UseCases.SearchObject.Dtos
{
    public record SearchObjectRequest : IRequest<Result<SearchObjectResponse>>
    {
        public string? Name { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
