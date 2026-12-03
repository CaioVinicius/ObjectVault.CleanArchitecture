using AutoMapper;
using ObjectVault.CleanArchitecture.Application.Ports.Objects;
using ObjectVault.CleanArchitecture.Application.Ports.Objects.Models.Add;
using ObjectVault.CleanArchitecture.Application.UseCases.CreateObject.Dtos;
using FluentResults;
using MediatR;

namespace ObjectVault.CleanArchitecture.Application.UseCases.CreateObject
{
    public class CreateObjectUseCase : IRequestHandler<CreateObjectRequest, Result<CreateObjectResponse>>
    {
        private readonly IObjectsPort _objectsPort;
        private readonly IMapper _mapper;

        public CreateObjectUseCase(IObjectsPort objectsPort, IMapper mapper)
        {
            _objectsPort = objectsPort;
            _mapper = mapper;
        }

        public async Task<Result<CreateObjectResponse>> Handle(CreateObjectRequest request, CancellationToken cancellationToken)
        {
            // Validate if the request is null
            if (request is null)
                Result.Fail<CreateObjectResponse>("Request cannot be null");

            // Map the incoming request to the AddObjectRequest model
            var createObjectRequest = _mapper.Map<AddObjectRequest>(request);

            // Call the port to add the new object asynchronously
            var response = await _objectsPort.Add(createObjectRequest, cancellationToken);

            // If the add operation failed, return the errors
            if (response.IsFailed)
                return Result.Fail<CreateObjectResponse>(response.Errors);

            // Map the successful response to the CreateObjectResponse DTO
            var createObjectResponse = _mapper.Map<CreateObjectResponse>(response.Value);

            // Return the successful result
            return Result.Ok(createObjectResponse);
        }
    }
}
