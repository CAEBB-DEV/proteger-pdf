using Avalonia.Controls;
using Avalonia.Input;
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
        DialogTitleTextBlock.Text = title;
        MessageTextBlock.Text = message;

        YesButton.IsVisible = isConfirmation;
        NoButton.IsVisible = isConfirmation;
        OkButton.IsVisible = !isConfirmation;

        TitleBar.PointerPressed += OnTitleBarPointerPressed;
    }

    private void OnTitleBarPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e);
        }
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e) => Close(false);

    private void OnYesClick(object? sender, RoutedEventArgs e) => Close(true);

    private void OnNoClick(object? sender, RoutedEventArgs e) => Close(false);

    private void OnOkClick(object? sender, RoutedEventArgs e) => Close(true);
}
