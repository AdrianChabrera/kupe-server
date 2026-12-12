namespace KupeServer.Api.Common.Helpers;

public static class SearchHelper
{
    public static string EscapeLike(string s) =>
        s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}