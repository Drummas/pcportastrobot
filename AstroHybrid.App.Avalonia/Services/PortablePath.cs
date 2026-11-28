using System;
using System.IO;

namespace AstroHybrid.App.Avalonia.Services;

/// <summary>
/// Keeps the paths stored in the launcher's config files relative to the project root whenever they point inside
/// it, so the whole AstroHybrid folder can be moved, copied or renamed. A path outside the project (the player's
/// game dump) has no relative form and stays absolute, and an absolute value that still carries the folder's old
/// name is found again below the current root. Mirrors AstroHybrid.App/Services/PortablePath.cs.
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
            if (Path.IsPathRooted(stored))
            {
                var full = Path.GetFullPath(stored);
                if (Exists(full)) return full;
                return FindUnderRoot(root, full) ?? full;
            }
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

    private static bool Exists(string path) => Directory.Exists(path) || File.Exists(path);

    /// <summary>
    /// The path was written when the folders above it had another name: walk up while the old folders are gone and
    /// return the first tail that exists below the current root. Null when nothing matches.
    /// </summary>
    private static string? FindUnderRoot(string root, string missing)
    {
        for (var dir = Path.GetDirectoryName(missing); !string.IsNullOrEmpty(dir); dir = Path.GetDirectoryName(dir))
        {
            if (Directory.Exists(dir)) return null;
            var tail = missing.Substring(dir.Length)
                .TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            if (tail.Length == 0) return null;
            var candidate = Path.GetFullPath(Path.Combine(root, tail));
            if (Exists(candidate)) return candidate;
        }
        return null;
    }
}
