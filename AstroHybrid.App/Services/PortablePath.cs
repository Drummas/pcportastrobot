using System;
using System.IO;

namespace AstroHybrid.App.Services
{
    // Config files written by the launcher keep every path that points inside the AstroHybrid folder relative to
    // that folder, so the whole installation can be moved, copied, renamed or zipped and still finds its runtime,
    // its dump, its logs and its settings. A path outside the project has no relative form and stays absolute.
    //
    // A value RecompLauncher wrote, or one from an older launcher, can still be absolute and carry the folder's
    // old name. Resolve looks for that path below the current root when the old one is gone, so renaming the
    // folder does not lose the game.
    public static class PortablePath
    {
        private static readonly StringComparison PathComparison =
            Path.DirectorySeparatorChar == '\\' ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

        // Path used by the app (absolute) -> the form written to a config file.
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
                // Path.GetRelativePath is not available on .NET Framework 4.8, this app's target.
                return full.Substring(fullRoot.Length + 1).Replace('\\', '/');
            }
            catch
            {
                // An unusable path is stored unchanged; Resolve keeps it usable.
                return path;
            }
        }

        // The form written to a config file -> the absolute path the app uses. Relative values resolve against the
        // current project root; absolute ones (older settings files, and paths outside the project) are used as
        // they are, unless the folders they point into are gone: then the same tail below the current root is
        // where the folder moved to.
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

        // The path was written when the folders above it had another name (renaming the AstroHybrid folder renames
        // everything below it): walk up while the old folders are gone and return the first tail that exists below
        // the current root. Null when nothing matches, so a path that really is missing (an unconnected drive, a
        // deleted dump) stays what it is.
        private static string? FindUnderRoot(string root, string missing)
        {
            for (var dir = Path.GetDirectoryName(missing); !string.IsNullOrEmpty(dir); dir = Path.GetDirectoryName(dir))
            {
                // The folder above the path is still there: the path itself is missing, not its location.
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
}
