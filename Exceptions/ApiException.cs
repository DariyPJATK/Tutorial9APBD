namespace UniversityTasksDbFirstApi.Exceptions;

public abstract class ApiException : Exception
{
    protected ApiException(int statusCode, string message) : base(message)
    {
        StatusCode = statusCode;
    }

    public int StatusCode { get; }
}
