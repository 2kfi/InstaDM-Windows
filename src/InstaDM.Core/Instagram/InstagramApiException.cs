using System.Net;

namespace InstaDM.Core.Instagram;

public sealed class InstagramApiException : Exception
{
    public InstagramApiException(
        string message,
        HttpStatusCode statusCode,
        int? apiErrorCode = null)
        : base(message)
    {
        StatusCode = statusCode;
        ApiErrorCode = apiErrorCode;
    }

    public HttpStatusCode StatusCode { get; }

    public int? ApiErrorCode { get; }
}
