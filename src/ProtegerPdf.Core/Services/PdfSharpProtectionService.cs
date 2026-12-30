using System.Security.Cryptography;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Security;
using ProtegerPdf.Core.Models;
using ProtegerPdf.Core.Validation;

namespace ProtegerPdf.Core.Services;

/// <summary>
/// Implementación del servicio de protección PDF basada en PDFsharp 6.2.4 (licencia MIT).
/// </summary>
public sealed class PdfSharpProtectionService : IPdfProtectionService
{
    private const string PasswordAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    public bool IsSupportedPdfFile(string filePath) =>
        PdfProtectionValidator.IsPdfFile(filePath);

    public void ValidateReadablePdf(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !IsSupportedPdfFile(filePath))
        {
            throw new InvalidOperationException(PdfProtectionValidator.InvalidFormatMessage);
        }

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(PdfProtectionValidator.MissingSourceFileMessage, filePath);
        }

        using PdfDocument _ = PdfReader.Open(filePath, PdfDocumentOpenMode.Import);
    }

    public string GenerateOwnerPassword(int length = 16)
    {
        if (length <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length), "La longitud debe ser mayor que cero.");
        }

        return RandomNumberGenerator.GetString(PasswordAlphabet, length);
    }

    public Task<PdfProtectionResult> ProtectAsync(
        PdfProtectionOptions options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(options);

        return Task.Run(() => ProtectCore(options, cancellationToken), cancellationToken);
    }

    private PdfProtectionResult ProtectCore(
        PdfProtectionOptions options,
        CancellationToken cancellationToken)
    {
        (bool isValid, string? validationError) = PdfProtectionValidator.Validate(options);
        if (!isValid)
        {
            return PdfProtectionResult.Fail(validationError ?? "Opciones de protección inválidas.");
        }

        string sourceFullPath = Path.GetFullPath(options.SourceFilePath);
        string outputFullPath = Path.GetFullPath(options.OutputFilePath);
        bool overwriteSource = PathsEqual(sourceFullPath, outputFullPath);

        string? outputDirectory = Path.GetDirectoryName(outputFullPath);
        if (!string.IsNullOrEmpty(outputDirectory) && !Directory.Exists(outputDirectory))
        {
            Directory.CreateDirectory(outputDirectory);
        }

        string targetSavePath = overwriteSource
            ? Path.Combine(
                outputDirectory ?? Path.GetTempPath(),
                $".{Path.GetFileNameWithoutExtension(outputFullPath)}.{Guid.NewGuid():N}.tmp")
            : outputFullPath;

        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            using (PdfDocument document = PdfReader.Open(sourceFullPath, PdfDocumentOpenMode.Modify))
            {
                cancellationToken.ThrowIfCancellationRequested();
                ApplySecuritySettings(document.SecuritySettings, options);
                document.Save(targetSavePath);
            }

            if (overwriteSource)
            {
                File.Move(targetSavePath, outputFullPath, overwrite: true);
            }

            return PdfProtectionResult.Ok(outputFullPath);
        }
        catch (OperationCanceledException)
        {
            CleanupTempFile(overwriteSource, targetSavePath);
            throw;
        }
        catch (PdfReaderException ex)
        {
            CleanupTempFile(overwriteSource, targetSavePath);
            return PdfProtectionResult.Fail(
                $"No se pudo leer el documento PDF (puede estar dañado o ya protegido con contraseña). Detalle: {ex.Message}");
        }
        catch (IOException ex)
        {
            CleanupTempFile(overwriteSource, targetSavePath);
            return PdfProtectionResult.Fail($"Error de entrada/salida al procesar el archivo PDF: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            CleanupTempFile(overwriteSource, targetSavePath);
            return PdfProtectionResult.Fail($"Sin permisos suficientes para acceder o guardar el archivo PDF: {ex.Message}");
        }
        catch (Exception ex)
        {
            CleanupTempFile(overwriteSource, targetSavePath);
            return PdfProtectionResult.Fail($"Ocurrió un error al proteger el documento PDF: {ex.Message}");
        }
    }

    private void ApplySecuritySettings(PdfSecuritySettings security, PdfProtectionOptions options)
    {
        if (options.LockOpening)
        {
            security.UserPassword = options.UserPassword!;
        }

        if (options.LockModification)
        {
            security.OwnerPassword = GenerateOwnerPassword(16);
            security.PermitModifyDocument = false;
            security.PermitAssembleDocument = false;
            security.PermitAnnotations = false;
            security.PermitFormsFill = false;
            security.PermitExtractContent = options.AllowCopy;
            security.PermitPrint = options.AllowPrint;
            security.PermitFullQualityPrint = options.AllowPrint && options.PrintQuality == PrintQuality.High;
        }
        else if (options.LockOpening)
        {
            security.OwnerPassword = options.UserPassword!;
            security.PermitModifyDocument = true;
            security.PermitAssembleDocument = true;
            security.PermitAnnotations = true;
            security.PermitFormsFill = true;
            security.PermitExtractContent = true;
            security.PermitPrint = true;
            security.PermitFullQualityPrint = true;
        }
    }

    private static bool PathsEqual(string first, string second)
    {
        StringComparison comparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;
        return string.Equals(first, second, comparison);
    }

    private static void CleanupTempFile(bool isTempFile, string path)
    {
        if (!isTempFile)
        {
            return;
        }

        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch
        {
            // Ignorar errores de limpieza del archivo temporal.
        }
    }
}
