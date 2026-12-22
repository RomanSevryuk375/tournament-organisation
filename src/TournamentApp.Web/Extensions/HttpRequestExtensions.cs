namespace TournamentApp.Web.Extensions;

public static class HttpRequestExtensions
{
    public static bool IsModalRequest(this HttpRequest request) =>
        string.Equals(request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(request.Headers["X-Modal-Request"], "1", StringComparison.Ordinal);
}
