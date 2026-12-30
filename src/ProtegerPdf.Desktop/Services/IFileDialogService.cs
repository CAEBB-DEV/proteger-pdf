namespace ProtegerPdf.Desktop.Services;

public interface IFileDialogService
{
    Task<string?> OpenPdfFileAsync();

    Task<string?> SavePdfFileAsync(string? suggestedFileName, string? initialDirectory);
}
