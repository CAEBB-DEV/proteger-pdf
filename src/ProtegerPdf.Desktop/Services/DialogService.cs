using Avalonia.Controls;
using ProtegerPdf.Desktop.Views;

namespace ProtegerPdf.Desktop.Services;

public sealed class DialogService : IDialogService
{
    private readonly Func<Window> _ownerProvider;

    public DialogService(Func<Window> ownerProvider)
    {
        _ownerProvider = ownerProvider ?? throw new ArgumentNullException(nameof(ownerProvider));
    }

    public Task ShowWarningAsync(string title, string message) =>
        ShowSingleButtonAsync(title, message);

    public Task ShowErrorAsync(string title, string message) =>
        ShowSingleButtonAsync(title, message);

    public async Task<bool> ShowConfirmationAsync(string title, string message)
    {
        Window owner = _ownerProvider();
        var dialog = new MessageDialogWindow(title, message, isConfirmation: true);
        bool? result = await dialog.ShowDialog<bool?>(owner);
        return result == true;
    }

    private async Task ShowSingleButtonAsync(string title, string message)
    {
        Window owner = _ownerProvider();
        var dialog = new MessageDialogWindow(title, message, isConfirmation: false);
        await dialog.ShowDialog<bool?>(owner);
    }
}
