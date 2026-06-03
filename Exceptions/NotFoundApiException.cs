namespace UniversityTasksDbFirstApi.Exceptions;

public sealed class NotFoundApiException : ApiException
{
    public NotFoundApiException(string message) : base(StatusCodes.Status404NotFound, message)
    {
    }
}
