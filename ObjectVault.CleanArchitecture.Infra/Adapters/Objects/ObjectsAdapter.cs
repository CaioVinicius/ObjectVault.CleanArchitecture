using ObjectVault.CleanArchitecture.Application.CustomExceptions;
using ObjectVault.CleanArchitecture.Application.Ports.Objects;
using ObjectVault.CleanArchitecture.Application.Ports.Objects.Models.Add;
using ObjectVault.CleanArchitecture.Application.Ports.Objects.Models.Delete;
using ObjectVault.CleanArchitecture.Application.Ports.Objects.Models.Update;
using ObjectVault.CleanArchitecture.Infra.Configs;
using FluentResults;
using Microsoft.Extensions.Logging;
using ObjectModel = ObjectVault.CleanArchitecture.Application.Ports.Objects.Models.Get.Object;

namespace ObjectVault.CleanArchitecture.Infra.Adapters.Objects
{
    public class ObjectsAdapter : IObjectsPort
    {
        private readonly ILogger<ObjectsAdapter> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ObjectsApiConfigs _objectConfig;

        public ObjectsAdapter(ILogger<ObjectsAdapter> logger, IHttpClientFactory httpClientFactory, ObjectsApiConfigs objectConfig)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _objectConfig = objectConfig;
        }

        // Retrieves an object by its ID from the external API
        public async Task<Result<ObjectModel?>> GetById(string id, CancellationToken cancellationToken)
        {
            var client = _httpClientFactory.CreateClient();
            var requestUrl = $"{_objectConfig.ObjectApiUrl}/objects/{id}";

            try
            {
                using var response = await client.GetAsync(requestUrl, cancellationToken);

                // Handles 404 Not Found response
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    _logger.LogWarning("Object with ID {Id} not found (404).", id);
                    return Result.Fail<ObjectModel?>(new NotFoundError("Object", id));
                }

                // Handles unsuccessful responses
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                    _logger.LogError("Error fetching object by ID {Id}: {StatusCode} - {ErrorContent}", id, response.StatusCode, errorContent);

                    return Result.Fail<ObjectModel?>(new ExternalServiceError($"Error fetching object: {response.StatusCode} - {errorContent}", "ObjectApi"));
                }

                // Deserializes the response content to ObjectModel
                await using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken);
                var obj = await System.Text.Json.JsonSerializer.DeserializeAsync<ObjectModel>(
                    contentStream,
                    new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true },
                    cancellationToken
                );

                if (obj is null)
                {
                    _logger.LogWarning("Object with ID {Id} not found or invalid response.", id);
                    return Result.Fail<ObjectModel?>("Object not found or invalid response.");
                }

                return Result.Ok<ObjectModel?>(obj);
            }
            catch (Exception ex)
            {
                // Handles unexpected exceptions
                _logger.LogError(ex, "Exception when trying to get existing object.");
                return Result.Fail<ObjectModel?>(new ExternalServiceError($"Unexpected error: {ex.Message}", "ObjectApi"));
            }
        }

        // Adds a new object via the external API
        public async Task<Result<AddObjectResponse>> Add(AddObjectRequest request, CancellationToken cancellationToken)
        {
            var client = _httpClientFactory.CreateClient();
            var requestUrl = $"{_objectConfig.ObjectApiUrl}/objects";

            try
            {
                // Serializes the request to JSON
                var json = System.Text.Json.JsonSerializer.Serialize(request, new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
                });
                using var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                using var response = await client.PostAsync(requestUrl, content, cancellationToken);

                // Handles unsuccessful responses
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                    _logger.LogError("Error creating new object: {StatusCode} - {ErrorContent}", response.StatusCode, errorContent);
                    return Result.Fail<AddObjectResponse>(new ExternalServiceError($"Error creating new object: {response.StatusCode} - {errorContent}", "ObjectApi"));
                }
                else
                {
                    _logger.LogInformation("New object created successfully.");
                }

                // Deserializes the response content to AddObjectResponse
                await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
                System.Text.Json.JsonSerializerOptions jsonSerializerOptions = new() { PropertyNameCaseInsensitive = true };
                var addObjectResponse = await System.Text.Json.JsonSerializer.DeserializeAsync<AddObjectResponse>(
                    responseStream,
                    jsonSerializerOptions,
                    cancellationToken
                );

                return Result.Ok(addObjectResponse!);
            }
            catch (Exception ex)
            {
                // Handles unexpected exceptions
                _logger.LogError(ex, "Exception when trying to create new object.");
                return Result.Fail<AddObjectResponse>(new ExternalServiceError($"Unexpected error: {ex.Message}", "ObjectApi"));
            }
        }

        // Lists all objects from the external API
        public async Task<Result<List<ObjectModel>>> ListAll(CancellationToken cancellationToken)
        {
            var client = _httpClientFactory.CreateClient();
            var requestUrl = $"{_objectConfig.ObjectApiUrl}/objects";

            try
            {
                using var response = await client.GetAsync(requestUrl, cancellationToken);

                // Handles unsuccessful responses
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                    _logger.LogError("Error listing all objects: {StatusCode} - {ErrorContent}", response.StatusCode, errorContent);
                    return Result.Fail<List<ObjectModel>>(new ExternalServiceError($"Error listing all objects: {response.StatusCode} - {errorContent}", "ObjectApi"));
                }

                // Deserializes the response content to a list of ObjectModel
                await using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken);
                var objects = await System.Text.Json.JsonSerializer.DeserializeAsync<List<ObjectModel>>(
                    contentStream,
                    new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true },
                    cancellationToken
                ) ?? [];

                return Result.Ok(objects);
            }
            catch (HttpRequestException ex)
            {
                // Handles HTTP request exceptions
                _logger.LogError(ex, "Error fetching objects from {RequestUrl}", requestUrl);
                return Result.Fail<List<ObjectModel>>(new ExternalServiceError($"Unexpected error: {ex.Message}", "ObjectApi"));
            }
        }

        // Deletes an object by its ID via the external API
        public async Task<Result<DeleteObjectResponse>> Delete(string id, CancellationToken cancellationToken)
        {
            var client = _httpClientFactory.CreateClient();
            var requestUrl = $"{_objectConfig.ObjectApiUrl}/objects/{id}";

            try
            {
                using var response = await client.DeleteAsync(requestUrl, cancellationToken);

                // Handles unsuccessful responses
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                    _logger.LogError("Error removing object with ID {Id}: {StatusCode} - {ErrorContent}", id, response.StatusCode, errorContent);
                    return Result.Fail<DeleteObjectResponse>(new ExternalServiceError($"Error deleting object with ID {id}: {response.StatusCode} - {errorContent}", "ObjectApi"));
                }
                else
                {
                    _logger.LogInformation("Object with ID {Id} removed successfully.", id);
                }

                // Deserializes the response content to DeleteObjectResponse
                await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
                var deleteResponse = await System.Text.Json.JsonSerializer.DeserializeAsync<DeleteObjectResponse>(
                    responseStream,
                    new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true },
                    cancellationToken
                );

                return Result.Ok(deleteResponse!);
            }
            catch (Exception ex)
            {
                // Handles unexpected exceptions
                _logger.LogError(ex, "Exception when trying to remove object with ID {Id}", id);
                return Result.Fail<DeleteObjectResponse>(new ExternalServiceError($"Unexpected error: {ex.Message}", "ObjectApi"));
            }
        }

        // Updates an existing object via the external API
        public async Task<Result<UpdateObjectRequestResponse>> Update(UpdateObjectRequest request, CancellationToken cancellationToken)
        {
            var client = _httpClientFactory.CreateClient();
            var requestUrl = $"{_objectConfig.ObjectApiUrl}/objects/{request.Id}";

            try
            {
                // Serializes the update request to JSON
                var json = System.Text.Json.JsonSerializer.Serialize(request, new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
                });
                using var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                using var response = await client.PutAsync(requestUrl, content, cancellationToken);

                // Handles unsuccessful responses
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                    _logger.LogError("Error updating object with ID {Id}: {StatusCode} - {ErrorContent}", request.Id, response.StatusCode, errorContent);
                    return Result.Fail<UpdateObjectRequestResponse>(new ExternalServiceError($"Error updating object with ID {request.Id}: {response.StatusCode} - {errorContent}", "ObjectApi"));
                }
                else
                {
                    _logger.LogInformation("Object with ID {Id} updated successfully.", request.Id);
                }

                // Deserializes the response content to UpdateObjectRequestResponse
                await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
                var updateResponse = await System.Text.Json.JsonSerializer.DeserializeAsync<UpdateObjectRequestResponse>(
                    responseStream,
                    new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true },
                    cancellationToken
                );

                return Result.Ok(updateResponse!);
            }
            catch (Exception ex)
            {
                // Handles unexpected exceptions
                _logger.LogError(ex, "Exception when trying to update object with ID {Id}", request.Id);
                return Result.Fail<UpdateObjectRequestResponse>(new ExternalServiceError($"Unexpected error: {ex.Message}", "ObjectApi"));
            }
        }
    }
}
