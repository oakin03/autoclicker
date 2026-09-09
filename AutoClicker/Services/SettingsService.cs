using System.Text.Json;
using Avalonia.Input;
using AutoClicker.Models;

namespace AutoClicker.Services;

public sealed class SettingsService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private readonly string _settingsPath;

    public SettingsService()
    {
        var root = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var dir = Path.Combine(root, "AutoClicker");
        _settingsPath = Path.Combine(dir, "settings.json");
    }

    public Key LoadHotkey()
    {
        var settings = LoadSettings();
        return Enum.TryParse<Key>(settings.Hotkey, true, out var key) ? key : Key.F6;
    }

    public AppLanguage? LoadLanguage()
    {
        var settings = LoadSettings();
        return Enum.TryParse<AppLanguage>(settings.Language, true, out var language) ? language : null;
    }

    public void SaveHotkey(Key key)
    {
        var settings = LoadSettings();
        settings.Hotkey = key.ToString();
        SaveSettings(settings);
    }

    public void SaveLanguage(AppLanguage language)
    {
        var settings = LoadSettings();
        settings.Language = language.ToString();
        SaveSettings(settings);
    }

    private AppSettings LoadSettings()
    {
        try
        {
            if (!File.Exists(_settingsPath))
                return new AppSettings();

            var json = File.ReadAllText(_settingsPath);
            return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
        }
        catch
        {
            return new AppSettings();
        }
    }

    private void SaveSettings(AppSettings settings)
    {
        var dir = Path.GetDirectoryName(_settingsPath)!;
        Directory.CreateDirectory(dir);
        var json = JsonSerializer.Serialize(settings, JsonOptions);
        var temp = _settingsPath + ".tmp";
        File.WriteAllText(temp, json);
        File.Move(temp, _settingsPath, true);
    }
}
