using System.IO.Compression;

namespace FileAnalysisService.UseCases.Reports.Analyze;

public static class BuildChecker
{
    public static (bool Success, string Details) Check(string fileName, byte[] bytes)
    {
        if (bytes.Length == 0)
            return (false, "file is empty (0 bytes)");

        var name = string.IsNullOrWhiteSpace(fileName) ? "file" : fileName;
        if (name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) || LooksLikeZip(bytes))
            return CheckZip(bytes);

        if (name.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase)
            || name.EndsWith(".sln", StringComparison.OrdinalIgnoreCase)
            || name.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
            return (true, "single source file looks like a project entry: " + name);

        return (false, "not a zip and not a known project file: " + name);
    }

    private static bool LooksLikeZip(byte[] bytes) =>
        bytes.Length >= 2 && bytes[0] == 0x50 && bytes[1] == 0x4B;

    private static (bool Success, string Details) CheckZip(byte[] bytes)
    {
        try
        {
            using var ms = new MemoryStream(bytes);
            using var zip = new ZipArchive(ms, ZipArchiveMode.Read);
            var names = zip.Entries
                .Select(e => e.FullName.Replace('\\', '/'))
                .Where(n => !n.EndsWith('/'))
                .ToList();

            if (names.Count == 0)
                return (false, "zip has no files");

            var onlyReadme = names.All(n =>
            {
                var file = Path.GetFileName(n);
                return file.Equals("README.md", StringComparison.OrdinalIgnoreCase)
                    || file.Equals("README", StringComparison.OrdinalIgnoreCase);
            });
            if (onlyReadme)
                return (false, "archive contains only README");

            var hasProject = names.Any(n =>
                n.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase)
                || n.EndsWith(".sln", StringComparison.OrdinalIgnoreCase)
                || n.EndsWith("Program.cs", StringComparison.OrdinalIgnoreCase)
                || n.EndsWith("Dockerfile", StringComparison.OrdinalIgnoreCase));

            if (!hasProject)
                return (false, "no .csproj / .sln / Program.cs / Dockerfile");

            return (true, "found a project entry point in the archive");
        }
        catch (InvalidDataException)
        {
            return (false, "file looks like zip but cannot be opened");
        }
    }
}
