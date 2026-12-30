using ProtegerPdf.Core.Models;
using ProtegerPdf.Core.Validation;

namespace ProtegerPdf.Core.Tests;

public sealed class PdfProtectionValidatorTests
{
    [Theory]
    [InlineData("documento.pdf", true)]
    [InlineData("DOCUMENTO.PDF", true)]
    [InlineData("/ruta/con/espacios/archivo.Pdf", true)]
    [InlineData("documento.docx", false)]
    [InlineData("imagen.png", false)]
    [InlineData("sin_extension", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsPdfFile_ValidatesExtension(string? path, bool expected)
    {
        Assert.Equal(expected, PdfProtectionValidator.IsPdfFile(path));
    }

    [Fact]
    public void ValidateSelection_ReturnsError_WhenNoProtectionSelected()
    {
        (bool isValid, string? error) = PdfProtectionValidator.ValidateSelection(
            lockOpening: false,
            userPassword: null,
            lockModification: false,
            allowPrint: false,
            printQuality: PrintQuality.None);

        Assert.False(isValid);
        Assert.Equal(PdfProtectionValidator.MissingProtectionOptionMessage, error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ValidateSelection_ReturnsError_WhenLockOpeningWithoutPassword(string? password)
    {
        (bool isValid, string? error) = PdfProtectionValidator.ValidateSelection(
            lockOpening: true,
            userPassword: password,
            lockModification: false,
            allowPrint: false,
            printQuality: PrintQuality.None);

        Assert.False(isValid);
        Assert.Equal(PdfProtectionValidator.MissingPasswordMessage, error);
    }

    [Fact]
    public void ValidateSelection_ReturnsError_WhenAllowPrintWithoutQuality()
    {
        (bool isValid, string? error) = PdfProtectionValidator.ValidateSelection(
            lockOpening: false,
            userPassword: null,
            lockModification: true,
            allowPrint: true,
            printQuality: PrintQuality.None);

        Assert.False(isValid);
        Assert.Equal(PdfProtectionValidator.MissingPrintQualityMessage, error);
    }

    [Theory]
    [InlineData(true, "secreto123", false, false, PrintQuality.None)]
    [InlineData(false, null, true, false, PrintQuality.None)]
    [InlineData(false, null, true, true, PrintQuality.Low)]
    [InlineData(false, null, true, true, PrintQuality.High)]
    [InlineData(true, "secreto123", true, true, PrintQuality.High)]
    public void ValidateSelection_ReturnsValid_ForValidCombinations(
        bool lockOpening,
        string? password,
        bool lockModification,
        bool allowPrint,
        PrintQuality quality)
    {
        (bool isValid, string? error) = PdfProtectionValidator.ValidateSelection(
            lockOpening,
            password,
            lockModification,
            allowPrint,
            quality);

        Assert.True(isValid);
        Assert.Null(error);
    }
}
