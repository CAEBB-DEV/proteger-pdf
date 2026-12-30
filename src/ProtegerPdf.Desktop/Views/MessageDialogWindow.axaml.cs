using Avalonia.Controls;
using Avalonia.Interactivity;

namespace ProtegerPdf.Desktop.Views;

public partial class MessageDialogWindow : Window
{
    public MessageDialogWindow()
        : this("Información", string.Empty, isConfirmation: false)
    {
    }

    public MessageDialogWindow(string title, string message, bool isConfirmation)
    {
        InitializeComponent();

        Title = title;
        MessageTextBlock.Text = message;

        YesButton.IsVisible = isConfirmation;
        NoButton.IsVisible = isConfirmation;
        OkButton.IsVisible = !isConfirmation;
    }

    private void OnYesClick(object? sender, RoutedEventArgs e) => Close(true);

    private void OnNoClick(object? sender, RoutedEventArgs e) => Close(false);

    private void OnOkClick(object? sender, RoutedEventArgs e) => Close(true);
}
