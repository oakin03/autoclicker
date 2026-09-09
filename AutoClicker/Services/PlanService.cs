using System.Text.Json;
using System.Text.Json.Serialization;
using AutoClicker.Models;

namespace AutoClicker.Services;

public sealed class PlanService
{
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private static string SettingsDirectory =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AutoClicker");

    private static string LastPlanFile => Path.Combine(SettingsDirectory, "lastplan.txt");

    public async Task SaveAsync(string path, ClickPlan plan, CancellationToken token = default)
    {
        PlanValidator.Validate(plan);
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);

        var tempPath = path + ".tmp";
        try
        {
            await using (var stream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None, 16_384, true))
                await JsonSerializer.SerializeAsync(stream, plan, _jsonOptions, token);

            File.Move(tempPath, path, true);
            RememberLastPlan(path);
        }
        finally
        {
            if (File.Exists(tempPath))
                File.Delete(tempPath);
        }
    }

    public async Task<ClickPlan> LoadAsync(string path, CancellationToken token = default)
    {
        var fileInfo = new FileInfo(path);
        if (!fileInfo.Exists)
            throw new FileNotFoundException(LocalizationService.T("plan.file.notfound"), path);
        if (fileInfo.Length > AppLimits.MaxPlanFileBytes)
            throw new InvalidDataException(LocalizationService.T("plan.file.toolarge"));

        await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 16_384, true);
        var plan = await JsonSerializer.DeserializeAsync<ClickPlan>(stream, _jsonOptions, token)
                   ?? throw new InvalidDataException(LocalizationService.T("plan.file.unreadable"));

        // Eski WinForms kayıtları Version alanı taşımıyor; varsayılan değerle uyumludur.
        PlanValidator.Validate(plan);
        RememberLastPlan(path);
        return plan;
    }

    public string? TryGetLastPlanPath()
    {
        try
        {
            if (!File.Exists(LastPlanFile)) return null;
            var path = File.ReadAllText(LastPlanFile).Trim();
            return File.Exists(path) ? path : null;
        }
        catch
        {
            return null;
        }
    }

    private static void RememberLastPlan(string path)
    {
        Directory.CreateDirectory(SettingsDirectory);
        File.WriteAllText(LastPlanFile, Path.GetFullPath(path));
    }
}
