namespace JobApplicationTracker.Api.Helpers;

public static class FileHelpers
{
    public static string GetApplicationDirectory(string companyName, string jobTitle, DateTime applicationDate)
    {
        return string.Join('_', [companyName.Replace(' ', '_'), jobTitle.Replace(' ', '_'), applicationDate.ToString("MM_dd_yyyy")]);
    }
}
