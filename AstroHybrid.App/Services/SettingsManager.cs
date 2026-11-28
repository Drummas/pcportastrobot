using System;
using System.IO;
using System.Text.Json;
using AstroHybrid.App.Models;

namespace AstroHybrid.App.Services
{
    public class SettingsManager
    {
        private readonly string _rootDirectory;
        private readonly string _settingsPath;
        private readonly JsonSerializerOptions _jsonOptions;
        private AppSettings? _cachedSettings;

        public SettingsManager(string rootDirectory)
        {
            _rootDirectory = rootDirectory;
            _settingsPath = Path.Combine(rootDirectory, "Build", "astrohybrid-settings.json");
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true
            };
        }

        public AppSettings Load()
        {
            if (_cachedSettings != null)
                return _cachedSettings;

            var parsed = TryLoadFile(_settingsPath) ?? TryLoadFile(_settingsPath + ".bak");
            if (parsed != null)
            {
                ResolvePaths(parsed);
                parsed.NormalizeRumble();
                _cachedSettings = parsed;
                return _cachedSettings;
            }

            _cachedSettings = new AppSettings();
            return _cachedSettings;
        }

        private AppSettings? TryLoadFile(string path)
        {
            if (!File.Exists(path)) return null;
            try
            {
                var json = File.ReadAllText(path);
                if (string.IsNullOrWhiteSpace(json)) return null;
                return JsonSerializer.Deserialize<AppSettings>(json, _jsonOptions);
            }
            catch
            {
                return null;
            }
        }

        public void Save(AppSettings settings)
        {
            _cachedSettings = settings;
            var directory = Path.GetDirectoryName(_settingsPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Paths inside the project are written relative to it, so the folder can be moved or renamed as a
            // whole. The in-memory settings keep their absolute paths: the rest of the launcher uses them as they
            // are.
            //
            // gameDumpPath belongs to RecompLauncher (recomplauncher.json maps "game_path": "gameDumpPath" to
            // it): Profile::prepare writes the dump folder the player picked there as a plain JSON string, which
            // can be any path, and nothing reads it back, so a dump that sits inside the project is stored
            // relative like every other path. The absolute value RecompLauncher itself writes loads as it is.
            // installationManifest holds this launcher's own copy of both paths, and both go relative.
            var installPath = settings.InstallPath;
            var gameDumpPath = settings.GameDumpPath;
            var manifest = settings.InstallationManifest;
            var manifestInstallPath = manifest?.InstallationPath;
            var manifestDumpPath = manifest?.GameDumpPath;
            string json;
            try
            {
                settings.InstallPath = PortablePath.Store(_rootDirectory, installPath);
                settings.GameDumpPath = PortablePath.Store(_rootDirectory, gameDumpPath);
                if (manifest != null)
                {
                    manifest.InstallationPath = PortablePath.Store(_rootDirectory, manifest.InstallationPath) ?? "";
                    manifest.GameDumpPath = PortablePath.Store(_rootDirectory, manifest.GameDumpPath) ?? "";
                }
                json = JsonSerializer.Serialize(settings, _jsonOptions);
            }
            finally
            {
                settings.InstallPath = installPath;
                settings.GameDumpPath = gameDumpPath;
                if (manifest != null)
                {
                    manifest.InstallationPath = manifestInstallPath ?? "";
                    manifest.GameDumpPath = manifestDumpPath ?? "";
                }
            }

            var tempPath = _settingsPath + ".tmp";
            var backupPath = _settingsPath + ".bak";
            File.WriteAllText(tempPath, json);
            if (File.Exists(_settingsPath))
            {
                File.Replace(tempPath, _settingsPath, backupPath, ignoreMetadataErrors: true);
            }
            else
            {
                File.Move(tempPath, _settingsPath);
            }
        }

        // Relative paths in the file resolve against the current project root; absolute ones (older settings
        // files, values RecompLauncher wrote, paths outside the project) are used as they are, unless the folder
        // they point into was renamed: then the path is found again below this root. Every stored path goes
        // through Resolve, the dump included, so none of them depends on the folder the launcher was started
        // from.
        private void ResolvePaths(AppSettings settings)
        {
            settings.InstallPath = PortablePath.Resolve(_rootDirectory, settings.InstallPath);
            settings.GameDumpPath = PortablePath.Resolve(_rootDirectory, settings.GameDumpPath);
            var manifest = settings.InstallationManifest;
            if (manifest != null)
            {
                manifest.InstallationPath = PortablePath.Resolve(_rootDirectory, manifest.InstallationPath) ?? "";
                manifest.GameDumpPath = PortablePath.Resolve(_rootDirectory, manifest.GameDumpPath) ?? "";
            }
        }

        public string GetSettingsPath() => _settingsPath;
    }
}