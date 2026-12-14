using Microsoft.Extensions.Hosting;

namespace EDUQuest.Infrastructure.Storage;

/// <summary>
/// Where uploaded files live and which file types are accepted.
/// Files are stored next to the project (ContentRoot/uploads) and NOT under wwwroot,
/// so they can only be reached through the API actions that check who is asking.
/// </summary>
public static class UploadStorage
{
    public const string UploadsFolderName = "uploads";

    /// <summary>200 MB, the single limit used by the API, the form options and the UI.</summary>
    public const long MaxUploadBytes = 200L * 1024 * 1024;

    /// <summary>Only these extensions are accepted for uploaded course files and images.</summary>
    public static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".mp4", ".webm", ".mov", ".mp3",
        ".doc", ".docx", ".ppt", ".pptx", ".xls", ".xlsx", ".txt", ".zip",
        ".png", ".jpg", ".jpeg", ".gif", ".webp"
    };

    /// <summary>Content type is derived from the (already whitelisted) extension, never trusted from the client.</summary>
    public static string ContentTypeFor(string extension) => extension.ToLowerInvariant() switch
    {
        ".pdf" => "application/pdf",
        ".mp4" => "video/mp4",
        ".webm" => "video/webm",
        ".mov" => "video/quicktime",
        ".mp3" => "audio/mpeg",
        ".doc" => "application/msword",
        ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        ".ppt" => "application/vnd.ms-powerpoint",
        ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
        ".xls" => "application/vnd.ms-excel",
        ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        ".txt" => "text/plain",
        ".zip" => "application/zip",
        ".png" => "image/png",
        ".jpg" => "image/jpeg",
        ".jpeg" => "image/jpeg",
        ".gif" => "image/gif",
        ".webp" => "image/webp",
        _ => "application/octet-stream"
    };

    public static bool IsAllowedExtension(string fileName)
        => AllowedExtensions.Contains(Path.GetExtension(fileName));

    /// <summary>The current upload folder: &lt;content root&gt;/uploads (outside wwwroot).</summary>
    public static string Root(IHostEnvironment env)
        => Path.Combine(env.ContentRootPath, UploadsFolderName);

    /// <summary>
    /// Resolves a stored relative path to a file on disk, or null when it is not there.
    /// Files uploaded before the move to the private folder still sit under wwwroot/uploads,
    /// so that location is checked too.
    /// </summary>
    public static string? ResolveExisting(IHostEnvironment env, string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath)) return null;

        var cleaned = relativePath.Replace('\\', '/').TrimStart('/');
        if (cleaned.Contains("..", StringComparison.Ordinal)) return null;

        var candidates = new List<string>();
        if (cleaned.StartsWith($"{UploadsFolderName}/", StringComparison.OrdinalIgnoreCase))
        {
            // Legacy rows store "uploads/courses/<file>".
            candidates.Add(Path.Combine(env.ContentRootPath, cleaned));
            candidates.Add(Path.Combine(env.ContentRootPath, "wwwroot", cleaned));
        }
        else
        {
            candidates.Add(Path.Combine(Root(env), cleaned));
            candidates.Add(Path.Combine(env.ContentRootPath, "wwwroot", UploadsFolderName, cleaned));
        }

        return candidates.FirstOrDefault(File.Exists);
    }
}
