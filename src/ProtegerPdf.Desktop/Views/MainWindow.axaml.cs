using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using ProtegerPdf.Desktop.ViewModels;

namespace ProtegerPdf.Desktop.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        TitleBar.PointerPressed += OnTitleBarPointerPressed;
        DropZoneBorder.PointerPressed += OnDropZonePointerPressed;
        DropZoneBorder.AddHandler(DragDrop.DragOverEvent, OnDropZoneDragOver);
        DropZoneBorder.AddHandler(DragDrop.DragLeaveEvent, OnDropZoneDragLeave);
        DropZoneBorder.AddHandler(DragDrop.DropEvent, OnDropZoneDrop);
    }

    private MainWindowViewModel? ViewModel => DataContext as MainWindowViewModel;

    private void OnTitleBarPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e);
        }
    }

    private void OnMinimizeClick(object? sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private void OnDropZonePointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }

        if (ViewModel?.SelectDocumentCommand.CanExecute(null) == true)
        {
            ViewModel.SelectDocumentCommand.Execute(null);
        }
    }

    private void OnDropZoneDragOver(object? sender, DragEventArgs e)
    {
        bool hasFiles = e.DataTransfer.Contains(DataFormat.File);
        e.DragEffects = hasFiles ? DragDropEffects.Copy : DragDropEffects.None;

        if (ViewModel is not null)
        {
            ViewModel.IsDragOver = hasFiles;
        }

        e.Handled = true;
    }

    private void OnDropZoneDragLeave(object? sender, DragEventArgs e)
    {
        if (ViewModel is not null)
        {
            ViewModel.IsDragOver = false;
        }
    }

    private async void OnDropZoneDrop(object? sender, DragEventArgs e)
    {
        if (ViewModel is not null)
        {
            ViewModel.IsDragOver = false;
        }

        IStorageItem[]? files = e.DataTransfer.TryGetFiles();
        if (files is null || files.Length == 0 || ViewModel is null)
        {
            return;
        }

        string? localPath = files[0].TryGetLocalPath();
        if (!string.IsNullOrWhiteSpace(localPath))
        {
            await ViewModel.LoadFileAsync(localPath);
        }

        e.Handled = true;
    }
}
