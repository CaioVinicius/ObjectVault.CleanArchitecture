using FluentResults;

namespace ObjectVault.CleanArchitecture.Application.CustomExceptions
{
    public class ExternalServiceError : Error
    {
        public ExternalServiceError(string message, string? service = null)
            : base(message)
        {
            Metadata.Add("ErrorType", "ExternalService");
            if (service != null)
                Metadata.Add("Service", service);
        }
    }
}
