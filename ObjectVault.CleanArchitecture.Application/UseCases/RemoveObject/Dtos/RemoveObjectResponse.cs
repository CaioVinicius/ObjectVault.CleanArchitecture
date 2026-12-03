namespace ObjectVault.CleanArchitecture.Application.UseCases.RemoveObject.Dtos
{
    public record RemoveObjectResponse
    {
        public RemoveObjectResponse(string? message)
        {
            Message = message;
        }

        public string? Message { get; set; }
    }
}
