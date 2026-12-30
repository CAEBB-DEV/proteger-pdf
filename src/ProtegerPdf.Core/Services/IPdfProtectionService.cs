using ProtegerPdf.Core.Models;

namespace ProtegerPdf.Core.Services;

/// <summary>
/// Contrato del servicio encargado de validar y proteger archivos PDF.
/// </summary>
public interface IPdfProtectionService
{
    bool IsSupportedPdfFile(string filePath);

    void ValidateReadablePdf(string filePath);

    string GenerateOwnerPassword(int length = 16);

    Task<PdfProtectionResult> ProtectAsync(
        PdfProtectionOptions options,
        CancellationToken cancellationToken = default);
}
