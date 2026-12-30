namespace ProtegerPdf.Core.Models;

/// <summary>
/// Resultado de la operación de protección de un documento PDF.
/// </summary>
public sealed record PdfProtectionResult(bool IsSuccess, string? OutputFilePath, string? ErrorMessage)
{
    public static PdfProtectionResult Ok(string outputFilePath) =>
        new(true, outputFilePath, null);

    public static PdfProtectionResult Fail(string errorMessage) =>
        new(false, null, errorMessage);
}
