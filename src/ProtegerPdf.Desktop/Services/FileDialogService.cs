using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace ProtegerPdf.Desktop.Services;

public sealed class FileDialogService : IFileDialogService
{
    private static readonly FilePickerFileType PdfFileType = new("Documento PDF")
    {
        Patterns = ["*.pdf"],
        MimeTypes = ["application/pdf"]
    };

    private readonly Func<Window> _ownerProvider;

    public FileDialogService(Func<Window> ownerProvider)
    {
        _ownerProvider = ownerProvider ?? throw new ArgumentNullException(nameof(ownerProvider));
    }

    public async Task<string?> OpenPdfFileAsync()
    {
        Window owner = _ownerProvider();
        IStorageProvider? storage = TopLevel.GetTopLevel(owner)?.StorageProvider;
        if (storage is null)
        {
            return null;
        }

        IReadOnlyList<IStorageFile> files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Cargar Documento Pdf",
            AllowMultiple = false,
            FileTypeFilter = [PdfFileType]
        });

        return files.Count > 0 ? files[0].TryGetLocalPath() : null;
    }

    public async Task<string?> SavePdfFileAsync(string? suggestedFileName, string? initialDirectory)
    {
        Window owner = _ownerProvider();
        IStorageProvider? storage = TopLevel.GetTopLevel(owner)?.StorageProvider;
        if (storage is null)
        {
            return null;
        }

        IStorageFolder? startFolder = null;
        if (!string.IsNullOrWhiteSpace(initialDirectory) && Directory.Exists(initialDirectory))
        {
            startFolder = await storage.TryGetFolderFromPathAsync(initialDirectory);
        }

        IStorageFile? file = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Guardar Pdf Protegido",
            DefaultExtension = "pdf",
            ShowOverwritePrompt = true,
            SuggestedFileName = suggestedFileName,
            SuggestedStartLocation = startFolder,
            FileTypeChoices = [PdfFileType]
        });

        return file?.TryGetLocalPath();
    }
}
