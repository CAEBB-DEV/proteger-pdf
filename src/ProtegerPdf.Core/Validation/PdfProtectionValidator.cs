using ProtegerPdf.Core.Models;

namespace ProtegerPdf.Core.Validation;

/// <summary>
/// Validaciones de negocio previas a la carga y protección de documentos PDF.
/// </summary>
public static class PdfProtectionValidator
{
    public const string InvalidFormatMessage = "Formato de Archivo no permitido";
    public const string MissingPasswordMessage = "Por favor especifique una contraseña";
    public const string MissingPrintQualityMessage = "Por favor seleccione una calidad de impresión";
    public const string MissingProtectionOptionMessage = "Por favor seleccione al menos una opción de protección";
    public const string MissingSourceFileMessage = "Por favor seleccione un documento PDF válido";
    public const string MissingOutputPathMessage = "Por favor especifique una ruta de guardado válida";

    public static bool IsPdfFile(string? filePathOrName)
    {
        if (string.IsNullOrWhiteSpace(filePathOrName))
        {
            return false;
        }

        string extension = Path.GetExtension(filePathOrName);
        return string.Equals(extension, ".pdf", StringComparison.OrdinalIgnoreCase);
    }

    public static (bool IsValid, string? ErrorMessage) ValidateSelection(
        bool lockOpening,
        string? userPassword,
        bool lockModification,
        bool allowPrint,
        PrintQuality printQuality)
    {
        if (!lockOpening && !lockModification)
        {
            return (false, MissingProtectionOptionMessage);
        }

        if (lockOpening && string.IsNullOrWhiteSpace(userPassword))
        {
            return (false, MissingPasswordMessage);
        }

        if (lockModification && allowPrint && printQuality == PrintQuality.None)
        {
            return (false, MissingPrintQualityMessage);
        }

        return (true, null);
    }

    public static (bool IsValid, string? ErrorMessage) Validate(PdfProtectionOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (string.IsNullOrWhiteSpace(options.SourceFilePath)
            || !IsPdfFile(options.SourceFilePath)
            || !File.Exists(options.SourceFilePath))
        {
            return (false, MissingSourceFileMessage);
        }

        if (string.IsNullOrWhiteSpace(options.OutputFilePath))
        {
            return (false, MissingOutputPathMessage);
        }

        return ValidateSelection(
            options.LockOpening,
            options.UserPassword,
            options.LockModification,
            options.AllowPrint,
            options.PrintQuality);
    }
}
