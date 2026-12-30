using ProtegerPdf.Core.Models;

namespace ProtegerPdf.Desktop.ViewModels;

public sealed record PrintQualityOption(PrintQuality Quality, string DisplayText)
{
    public override string ToString() => DisplayText;
}
