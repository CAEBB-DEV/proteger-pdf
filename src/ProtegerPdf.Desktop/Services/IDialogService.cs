namespace ProtegerPdf.Desktop.Services;

public interface IDialogService
{
    Task ShowWarningAsync(string title, string message);

    Task ShowErrorAsync(string title, string message);

    Task<bool> ShowConfirmationAsync(string title, string message);
}
