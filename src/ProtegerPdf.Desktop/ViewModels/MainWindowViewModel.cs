using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProtegerPdf.Core.Models;
using ProtegerPdf.Core.Services;
using ProtegerPdf.Core.Validation;
using ProtegerPdf.Desktop.Services;

namespace ProtegerPdf.Desktop.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private const string DefaultDropText = "Arrastrar o Seleccionar Documento";
    private const string WarningTitle = "Acción Erronea";
    private const string InfoTitle = "Información";

    private readonly IPdfProtectionService _pdfProtectionService;
    private readonly IFileDialogService _fileDialogService;
    private readonly IDialogService _dialogService;
    private readonly IFileLauncherService _fileLauncherService;
    private readonly IThemeService _themeService;
    private readonly Action _exitAction;

    public MainWindowViewModel(
        IPdfProtectionService pdfProtectionService,
        IFileDialogService fileDialogService,
        IDialogService dialogService,
        IFileLauncherService fileLauncherService,
        IThemeService themeService,
        Action exitAction)
    {
        _pdfProtectionService = pdfProtectionService;
        _fileDialogService = fileDialogService;
        _dialogService = dialogService;
        _fileLauncherService = fileLauncherService;
        _themeService = themeService;
        _exitAction = exitAction;
        _isDarkTheme = _themeService.IsDarkTheme;

        PrintQualityOptions =
        [
            new PrintQualityOption(PrintQuality.Low, "Baja Calidad"),
            new PrintQualityOption(PrintQuality.High, "Alta Calidad")
        ];
    }

    public IReadOnlyList<PrintQualityOption> PrintQualityOptions { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasLoadedDocument))]
    [NotifyPropertyChangedFor(nameof(DropZoneText))]
    [NotifyCanExecuteChangedFor(nameof(ProtectDocumentCommand))]
    [NotifyCanExecuteChangedFor(nameof(ClearDocumentCommand))]
    private string? _loadedFilePath;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DropZoneText))]
    private string? _loadedFileName;

    [ObservableProperty]
    private bool _isDragOver;

    [ObservableProperty]
    private bool _lockOpening;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private bool _lockModification;

    [ObservableProperty]
    private bool _allowPrint;

    [ObservableProperty]
    private bool _allowCopy;

    [ObservableProperty]
    private PrintQualityOption? _selectedPrintQuality;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SelectDocumentCommand))]
    [NotifyCanExecuteChangedFor(nameof(ProtectDocumentCommand))]
    [NotifyCanExecuteChangedFor(nameof(ClearDocumentCommand))]
    private bool _isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ThemeToggleTooltip))]
    private bool _isDarkTheme;

    public string ThemeToggleTooltip =>
        IsDarkTheme ? "Cambiar a tema claro" : "Cambiar a tema oscuro";

    public bool HasLoadedDocument => !string.IsNullOrWhiteSpace(LoadedFilePath);

    public string DropZoneText =>
        HasLoadedDocument
            ? $"Documento Cargado: {LoadedFileName}"
            : DefaultDropText;

    partial void OnLockOpeningChanged(bool value)
    {
        if (!value)
        {
            Password = string.Empty;
        }
    }

    partial void OnLockModificationChanged(bool value)
    {
        if (!value)
        {
            AllowPrint = false;
            AllowCopy = false;
            SelectedPrintQuality = null;
        }
    }

    partial void OnAllowPrintChanged(bool value)
    {
        if (!value)
        {
            SelectedPrintQuality = null;
        }
    }

    private bool CanInteractWithDocument() => HasLoadedDocument && !IsBusy;

    private bool CanSelectDocument() => !IsBusy;

    [RelayCommand(CanExecute = nameof(CanSelectDocument))]
    private async Task SelectDocumentAsync()
    {
        string? filePath = await _fileDialogService.OpenPdfFileAsync();
        if (!string.IsNullOrWhiteSpace(filePath))
        {
            await LoadFileAsync(filePath);
        }
    }

    public async Task LoadFileAsync(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !_pdfProtectionService.IsSupportedPdfFile(filePath))
        {
            await _dialogService.ShowWarningAsync(WarningTitle, PdfProtectionValidator.InvalidFormatMessage);
            return;
        }

        try
        {
            _pdfProtectionService.ValidateReadablePdf(filePath);
            LoadedFilePath = filePath;
            LoadedFileName = Path.GetFileName(filePath);
        }
        catch (Exception ex)
        {
            await _dialogService.ShowWarningAsync(
                WarningTitle,
                $"No se pudo abrir el documento PDF. Verifique que no esté dañado ni protegido con contraseña.\n\nDetalle: {ex.Message}");
        }
    }

    [RelayCommand(CanExecute = nameof(CanInteractWithDocument))]
    private async Task ProtectDocumentAsync()
    {
        if (string.IsNullOrWhiteSpace(LoadedFilePath))
        {
            return;
        }

        PrintQuality printQuality = SelectedPrintQuality?.Quality ?? PrintQuality.None;
        (bool isValid, string? errorMessage) = PdfProtectionValidator.ValidateSelection(
            LockOpening,
            Password,
            LockModification,
            AllowPrint,
            printQuality);

        if (!isValid)
        {
            await _dialogService.ShowWarningAsync(WarningTitle, errorMessage ?? "Opciones de protección inválidas.");
            return;
        }

        string? initialDirectory = Path.GetDirectoryName(LoadedFilePath);
        string suggestedName = $"{Path.GetFileNameWithoutExtension(LoadedFilePath)}_protegido.pdf";
        string? outputPath = await _fileDialogService.SavePdfFileAsync(suggestedName, initialDirectory);
        if (string.IsNullOrWhiteSpace(outputPath))
        {
            return;
        }

        var options = new PdfProtectionOptions
        {
            SourceFilePath = LoadedFilePath,
            OutputFilePath = outputPath,
            LockOpening = LockOpening,
            UserPassword = LockOpening ? Password : null,
            LockModification = LockModification,
            AllowPrint = LockModification && AllowPrint,
            PrintQuality = LockModification && AllowPrint ? printQuality : PrintQuality.None,
            AllowCopy = LockModification && AllowCopy
        };

        try
        {
            IsBusy = true;
            PdfProtectionResult result = await _pdfProtectionService.ProtectAsync(options);
            if (!result.IsSuccess || string.IsNullOrWhiteSpace(result.OutputFilePath))
            {
                await _dialogService.ShowErrorAsync(
                    WarningTitle,
                    result.ErrorMessage ?? "No se pudo proteger el documento PDF.");
                return;
            }

            string savedPath = result.OutputFilePath;
            ClearDocument();

            bool openDocument = await _dialogService.ShowConfirmationAsync(
                InfoTitle,
                "Archivo Pdf Protegido, ¿Desea ver el Documento?");

            if (openDocument)
            {
                _fileLauncherService.OpenFile(savedPath);
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanInteractWithDocument))]
    private void ClearDocument()
    {
        LoadedFilePath = null;
        LoadedFileName = null;
        LockOpening = false;
        Password = string.Empty;
        LockModification = false;
        AllowPrint = false;
        AllowCopy = false;
        SelectedPrintQuality = null;
    }

    [RelayCommand]
    private void ToggleTheme()
    {
        _themeService.ToggleTheme();
        IsDarkTheme = _themeService.IsDarkTheme;
    }

    [RelayCommand]
    private void Exit()
    {
        _exitAction();
    }
}
