namespace ProtegerPdf.Desktop.Services;

public interface IThemeService
{
    bool IsDarkTheme { get; }

    void ApplySavedTheme();

    void ToggleTheme();

    void SetTheme(bool isDark);
}
