using ObjectVault.CleanArchitecture.Application.Ports.Objects;
using ObjectVault.CleanArchitecture.Application.UseCases.RemoveObject.Dtos;
using FluentResults;
using MediatR;

namespace ObjectVault.CleanArchitecture.Application.UseCases.RemoveObject
{
    public class RemoveObjectUseCase : IRequestHandler<RemoveObjectRequest, Result<RemoveObjectResponse>>
    {
        private readonly IObjectsPort _objectsPort;

        public RemoveObjectUseCase(IObjectsPort objectsPort)
        {
            _objectsPort = objectsPort;
        }

        public async Task<Result<RemoveObjectResponse>> Handle(RemoveObjectRequest request, CancellationToken cancellationToken)
        {
            // Validate the request object and its Id property
            if (request is null || string.IsNullOrEmpty(request.Id))
                return Result.Fail<RemoveObjectResponse>("Invalid request");

            // Check if the object exists before attempting to delete
            var existingObjectResponse = await _objectsPort.GetById(request.Id, cancellationToken);

            if (existingObjectResponse.IsFailed)
                return Result.Fail<RemoveObjectResponse>(existingObjectResponse.Errors);

            // Attempt to delete the object
            var deleteResponse = await _objectsPort.Delete(request.Id, cancellationToken);

            if (deleteResponse.IsFailed)
                return Result.Fail<RemoveObjectResponse>(deleteResponse.Errors);

            // Return success result with the delete message
            return Result.Ok(new RemoveObjectResponse(deleteResponse.Value.Message));
        }
    }
}
