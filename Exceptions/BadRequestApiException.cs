namespace UniversityTasksDbFirstApi.Exceptions;

public sealed class BadRequestApiException : ApiException
{
    public BadRequestApiException(string message) : base(StatusCodes.Status400BadRequest, message)
    {
    }
}
