using FluentResults;

namespace ObjectVault.CleanArchitecture.Application.CustomExceptions
{
    public class NotFoundError : Error
    {
        public NotFoundError(string entity, object key)
            : base($"{entity} with ID '{key}' was not found.")
        {
            Metadata.Add("ErrorType", "NotFound");
            Metadata.Add("Entity", entity);
            Metadata.Add("Key", key);
        }
    }
}
