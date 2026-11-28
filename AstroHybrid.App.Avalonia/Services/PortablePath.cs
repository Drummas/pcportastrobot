using System;
using System.IO;

namespace AstroHybrid.App.Avalonia.Services;

/// <summary>
/// Keeps the paths stored in the launcher's config files relative to the project root whenever they point inside
/// it, so the whole AstroHybrid folder can be moved or copied. A path outside the project (the player's game
/// dump) has no relative form and stays absolute. Mirrors AstroHybrid.App/Services/PortablePath.cs.
/// </summary>
public static class PortablePath
{
    private static readonly StringComparison PathComparison =
        Path.DirectorySeparatorChar == '\\' ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

    public static string? Store(string root, string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return path;
        try
        {
            var full = Path.GetFullPath(path)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            var fullRoot = Path.GetFullPath(root)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            if (!full.StartsWith(fullRoot + Path.DirectorySeparatorChar, PathComparison))
                return full;
            return full.Substring(fullRoot.Length + 1).Replace('\\', '/');
        }
        catch
        {
            return path;
        }
    }

    public static string? Resolve(string root, string? stored)
    {
        if (string.IsNullOrWhiteSpace(stored)) return stored;
        try
        {
            if (Path.IsPathRooted(stored)) return Path.GetFullPath(stored);
            var relative = stored
                .Replace('/', Path.DirectorySeparatorChar)
                .Replace('\\', Path.DirectorySeparatorChar);
            return Path.GetFullPath(Path.Combine(root, relative));
        }
        catch
        {
            return stored;
        }
    }
}
