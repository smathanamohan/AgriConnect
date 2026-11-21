namespace ClientApp.Services;

/// <summary>Keeps profile pictures on disk in App_Data/avatars (not publicly browsable).</summary>
public static class AvatarStore
{
    public const long MaxBytes = 2 * 1024 * 1024;
    private static readonly string[] Exts = [".jpg", ".png", ".webp"];

    private static string Dir(string root)
    {
        var d = Path.Combine(root, "App_Data", "avatars");
        Directory.CreateDirectory(d);
        return d;
    }

    /// <summary>Returns the stored file path for the user, or null.</summary>
    public static string? Find(string root, int userId) =>
        Exts.Select(e => Path.Combine(Dir(root), userId + e)).FirstOrDefault(File.Exists);

    /// <summary>A cache-busting version string, or "" when the user has no picture.</summary>
    public static string Version(string root, int userId)
    {
        var f = Find(root, userId);
        return f is null ? "" : File.GetLastWriteTimeUtc(f).Ticks.ToString();
    }

    public static string? ContentType(string path) => Path.GetExtension(path) switch
    {
        ".jpg" => "image/jpeg",
        ".png" => "image/png",
        ".webp" => "image/webp",
        _ => null
    };

    /// <summary>Detects the real image type from the file header. Returns the extension or null.</summary>
    public static string? Sniff(byte[] h)
    {
        if (h.Length >= 3 && h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF) return ".jpg";
        if (h.Length >= 8 && h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47) return ".png";
        if (h.Length >= 12 && h[0] == 'R' && h[1] == 'I' && h[2] == 'F' && h[3] == 'F'
            && h[8] == 'W' && h[9] == 'E' && h[10] == 'B' && h[11] == 'P') return ".webp";
        return null;
    }

    public static async Task SaveAsync(string root, int userId, string ext, Stream data)
    {
        Delete(root, userId);
        await using var fs = File.Create(Path.Combine(Dir(root), userId + ext));
        await data.CopyToAsync(fs);
    }

    public static void Delete(string root, int userId)
    {
        foreach (var e in Exts)
        {
            var p = Path.Combine(Dir(root), userId + e);
            if (File.Exists(p)) File.Delete(p);
        }
    }
}
