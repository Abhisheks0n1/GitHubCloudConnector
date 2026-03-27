namespace GitHubCloudConnector.Exceptions;

public class GitHubApiException : Exception
{
    public int StatusCode { get; }
    public GitHubApiException(string message, int statusCode = 500) : base(message)
    {
        StatusCode = statusCode;
    }
}