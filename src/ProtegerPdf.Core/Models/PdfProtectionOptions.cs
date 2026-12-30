namespace ProtegerPdf.Core.Models;

/// <summary>
/// Opciones de protección y permisos a aplicar sobre un archivo PDF.
/// </summary>
public sealed record PdfProtectionOptions
{
    public required string SourceFilePath { get; init; }

    public required string OutputFilePath { get; init; }

    public bool LockOpening { get; init; }

    public string? UserPassword { get; init; }

    public bool LockModification { get; init; }

    public bool AllowPrint { get; init; }

    public PrintQuality PrintQuality { get; init; } = PrintQuality.None;

    public bool AllowCopy { get; init; }
}
