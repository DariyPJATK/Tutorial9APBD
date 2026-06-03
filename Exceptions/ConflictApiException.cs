namespace UniversityTasksDbFirstApi.Exceptions;

public sealed class ConflictApiException : ApiException
{
    public ConflictApiException(string message) : base(StatusCodes.Status409Conflict, message)
    {
    }
}
