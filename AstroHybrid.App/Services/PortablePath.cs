using System;
using System.IO;

namespace AstroHybrid.App.Services
{
    // Config files written by the launcher keep every path that points inside the AstroHybrid folder relative to
    // that folder, so the whole installation can be moved, copied or zipped and still finds its runtime, its logs
    // and its settings. A path outside the project has no relative form and is kept absolute.
    //
    // The settings file's own gameDumpPath is never stored relatively, not even when the dump is inside the
    // project: RecompLauncher owns that field (recomplauncher.json, "game_path": "gameDumpPath") and only ever
    // writes an absolute path into it, so the launcher leaves it in that form. SettingsManager.Save has the
    // details.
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

        // The form written to a config file -> the absolute path the app uses. Absolute values (paths from older
        // settings files, and paths outside the project) are returned as they are.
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
}
