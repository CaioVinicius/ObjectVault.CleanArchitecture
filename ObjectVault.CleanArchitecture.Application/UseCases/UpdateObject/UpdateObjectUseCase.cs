using AutoMapper;
using ObjectVault.CleanArchitecture.Application.Ports.Objects;
using ObjectVault.CleanArchitecture.Application.UseCases.CreateObject.Dtos;
using ObjectVault.CleanArchitecture.Application.UseCases.UpdateObject.Dtos;
using FluentResults;
using MediatR;

namespace ObjectVault.CleanArchitecture.Application.UseCases.UpdateObject
{
    public class UpdateObjectUseCase : IRequestHandler<UpdateObjectRequest, Result<UpdateObjectResponse>>
    {
        private readonly IObjectsPort _objectsPort;
        private readonly IMapper _mapper;

        public UpdateObjectUseCase(IObjectsPort objectsPort, IMapper mapper)
        {
            _objectsPort = objectsPort;
            _mapper = mapper;
        }

        public async Task<Result<UpdateObjectResponse>> Handle(UpdateObjectRequest request, CancellationToken cancellationToken)
        {
            // Validate if the request is null
            if (request is null)
                Result.Fail<CreateObjectResponse>("Request cannot be null");

            // Retrieve the existing object by its ID
            var existingObjectResponse = await _objectsPort.GetById(request!.Id, cancellationToken);

            // If the object does not exist, return failure with errors
            if (existingObjectResponse.IsFailed)
                return Result.Fail<UpdateObjectResponse>(existingObjectResponse.Errors);

            // Map the incoming request to the domain update request model
            var updateRequest = _mapper.Map<Ports.Objects.Models.Update.UpdateObjectRequest>(request);

            // Call the update method on the port
            var updateResponse = await _objectsPort.Update(updateRequest, cancellationToken);

            // If the update failed, return failure with errors
            if (updateResponse.IsFailed)
                return Result.Fail<UpdateObjectResponse>(updateResponse.Errors);

            // Map the update response to the use case response DTO
            var response = _mapper.Map<UpdateObjectResponse>(updateResponse.Value);
            return response;
        }
    }
}
