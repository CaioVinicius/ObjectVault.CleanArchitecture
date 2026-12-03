using AutoMapper;
using ObjectVault.CleanArchitecture.Application.CustomExceptions;
using ObjectVault.CleanArchitecture.Application.Ports.Objects;
using ObjectVault.CleanArchitecture.Application.UseCases.SearchObject.Dtos;
using FluentResults;
using MediatR;
using ObjectModel = ObjectVault.CleanArchitecture.Application.UseCases.SearchObject.Dtos.Object;

namespace ObjectVault.CleanArchitecture.Application.UseCases.SearchObject
{
    public class SearchObjectUseCase : IRequestHandler<SearchObjectRequest, Result<SearchObjectResponse>>
    {
        private readonly IObjectsPort _objectsPort;
        private readonly IMapper _mapper;

        public SearchObjectUseCase(IObjectsPort objectsPort, IMapper mapper)
        {
            _objectsPort = objectsPort;
            _mapper = mapper;
        }

        public async Task<Result<SearchObjectResponse>> Handle(SearchObjectRequest request, CancellationToken cancellationToken)
        {
            // Retrieve all objects from the data source using the port
            var objectsResponse = await _objectsPort.ListAll(cancellationToken);

            // If retrieval failed, return the errors
            if (objectsResponse.IsFailed)
                return Result.Fail<SearchObjectResponse>(objectsResponse.Errors);

            var objects = objectsResponse.Value;

            // If no objects are found, return a NotFoundError
            if (objects is null || objects.Count == 0)
                return Result.Fail<SearchObjectResponse>(new NotFoundError("object", ""));

            // Filter objects by name if a name is provided in the request
            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                objects = [.. objects.Where(o => o.Name.Contains(request.Name, StringComparison.OrdinalIgnoreCase))];
            }

            // Calculate the number of items to skip for pagination
            int skip = (request.Page - 1) * request.PageSize;
            // Select the paginated objects
            var pagedObjects = objects
                .Skip(skip)
                .Take(request.PageSize)
                .ToList();

            // Map the paginated objects to the response DTO
            var mappedItems = _mapper.Map<List<ObjectModel>>(pagedObjects);

            // Return the paginated and mapped result with the total count
            return Result.Ok(new SearchObjectResponse
            {
                Items = mappedItems,
                TotalCount = objects.Count
            });
        }
    }
}
