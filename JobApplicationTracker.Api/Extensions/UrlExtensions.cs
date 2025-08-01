namespace JobApplicationTracker.Api.Extensions;

public static class UrlExtensions
{
    public static string NormalizeUrl(string url)
    {
        try
        {
            var uri = new Uri(url);
            return $"{uri.Scheme}://{uri.Host}{uri.AbsolutePath}".ToLower();
        }
        catch
        {
            return url.ToLower();
        }
    }
}
