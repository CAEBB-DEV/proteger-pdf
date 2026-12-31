using Avalonia;
using Avalonia.Styling;

namespace ProtegerPdf.Desktop.Services;

public sealed class ThemeService : IThemeService
{
    private const string LightValue = "Light";
    private const string DarkValue = "Dark";

    private readonly string _settingsFilePath;

    public ThemeService()
    {
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        _settingsFilePath = Path.Combine(appData, "ProtegerPdf", "theme.txt");
    }

    public bool IsDarkTheme { get; private set; }

    public void ApplySavedTheme()
    {
        bool isDark = LoadSavedPreference();
        ApplyTheme(isDark, persist: false);
    }

    public void ToggleTheme() => SetTheme(!IsDarkTheme);

    public void SetTheme(bool isDark) => ApplyTheme(isDark, persist: true);

    private void ApplyTheme(bool isDark, bool persist)
    {
        IsDarkTheme = isDark;

        if (Application.Current is not null)
        {
            Application.Current.RequestedThemeVariant = isDark
                ? ThemeVariant.Dark
                : ThemeVariant.Light;
        }

        if (persist)
        {
            SavePreference(isDark);
        }
    }

    private bool LoadSavedPreference()
    {
        try
        {
            if (!File.Exists(_settingsFilePath))
            {
                return false;
            }

            string value = File.ReadAllText(_settingsFilePath).Trim();
            return string.Equals(value, DarkValue, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    private void SavePreference(bool isDark)
    {
        try
        {
            string? directory = Path.GetDirectoryName(_settingsFilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(_settingsFilePath, isDark ? DarkValue : LightValue);
        }
        catch
        {
            // Ignorar errores de persistencia de preferencia visual.
        }
    }
}
