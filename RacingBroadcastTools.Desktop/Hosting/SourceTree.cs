namespace RacingBroadcastTools.Desktop.Hosting;

internal static class SourceTree
{
    public static string? Find(string relativePath)
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            var candidate = Path.Combine(directory.FullName, relativePath);
            if (Path.Exists(candidate))
                return candidate;
        }

        return null;
    }
}
