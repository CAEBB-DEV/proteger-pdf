using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using ProtegerPdf.Core.Models;
using ProtegerPdf.Core.Services;

namespace ProtegerPdf.Core.Tests;

public sealed class PdfSharpProtectionServiceTests : IDisposable
{
    private readonly string _tempDir;
    private readonly PdfSharpProtectionService _service = new();

    public PdfSharpProtectionServiceTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"proteger-pdf-tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_tempDir))
            {
                Directory.Delete(_tempDir, recursive: true);
            }
        }
        catch
        {
            // Ignorar errores de limpieza temporal.
        }
    }

    private string CreateSamplePdf(string fileName = "origen.pdf")
    {
        string path = Path.Combine(_tempDir, fileName);
        using var document = new PdfDocument();
        document.Info.Title = "Documento de prueba";
        document.AddPage();
        document.Save(path);
        return path;
    }

    [Fact]
    public void GenerateOwnerPassword_ReturnsExpectedLengthAndAlphabet()
    {
        const string allowed = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        string password = _service.GenerateOwnerPassword(16);

        Assert.Equal(16, password.Length);
        Assert.All(password, c => Assert.Contains(c, allowed));
    }

    [Fact]
    public async Task ProtectAsync_LockOpeningOnly_RequiresPasswordAndKeepsPermissions()
    {
        string source = CreateSamplePdf();
        string output = Path.Combine(_tempDir, "solo-apertura.pdf");

        PdfProtectionResult result = await _service.ProtectAsync(new PdfProtectionOptions
        {
            SourceFilePath = source,
            OutputFilePath = output,
            LockOpening = true,
            UserPassword = "ClaveApertura2026",
            LockModification = false
        });

        Assert.True(result.IsSuccess, result.ErrorMessage);
        Assert.True(File.Exists(output));

        // Sin contraseña debe fallar al abrir.
        Assert.Throws<PdfReaderException>(() => PdfReader.Open(output, PdfDocumentOpenMode.Import));

        // Con contraseña debe abrir y conservar permisos completos.
        using PdfDocument protectedDoc = PdfReader.Open(output, "ClaveApertura2026", PdfDocumentOpenMode.Import);
        Assert.Equal(1, protectedDoc.PageCount);
        Assert.True(protectedDoc.SecuritySettings.PermitModifyDocument);
        Assert.True(protectedDoc.SecuritySettings.PermitExtractContent);
        Assert.True(protectedDoc.SecuritySettings.PermitPrint);
        Assert.True(protectedDoc.SecuritySettings.PermitFullQualityPrint);
    }

    [Fact]
    public async Task ProtectAsync_LockModificationWithoutPrintOrCopy_DisablesAllRestrictedPermissions()
    {
        string source = CreateSamplePdf();
        string output = Path.Combine(_tempDir, "sin-impresion-ni-copia.pdf");

        PdfProtectionResult result = await _service.ProtectAsync(new PdfProtectionOptions
        {
            SourceFilePath = source,
            OutputFilePath = output,
            LockOpening = false,
            LockModification = true,
            AllowPrint = false,
            PrintQuality = PrintQuality.None,
            AllowCopy = false
        });

        Assert.True(result.IsSuccess, result.ErrorMessage);

        // Abre sin contraseña de usuario, pero con permisos restringidos.
        using PdfDocument protectedDoc = PdfReader.Open(output, PdfDocumentOpenMode.Import);
        Assert.False(protectedDoc.SecuritySettings.PermitModifyDocument);
        Assert.False(protectedDoc.SecuritySettings.PermitAssembleDocument);
        Assert.False(protectedDoc.SecuritySettings.PermitAnnotations);
        Assert.False(protectedDoc.SecuritySettings.PermitFormsFill);
        Assert.False(protectedDoc.SecuritySettings.PermitExtractContent);
        Assert.False(protectedDoc.SecuritySettings.PermitPrint);
        Assert.False(protectedDoc.SecuritySettings.PermitFullQualityPrint);
    }

    [Theory]
    [InlineData(PrintQuality.Low, false)]
    [InlineData(PrintQuality.High, true)]
    public async Task ProtectAsync_LockModificationWithPrintAndCopy_AppliesExactPermissionFlags(
        PrintQuality quality,
        bool expectedFullQuality)
    {
        string source = CreateSamplePdf($"src-{quality}.pdf");
        string output = Path.Combine(_tempDir, $"permisos-{quality}.pdf");

        PdfProtectionResult result = await _service.ProtectAsync(new PdfProtectionOptions
        {
            SourceFilePath = source,
            OutputFilePath = output,
            LockOpening = false,
            LockModification = true,
            AllowPrint = true,
            PrintQuality = quality,
            AllowCopy = true
        });

        Assert.True(result.IsSuccess, result.ErrorMessage);

        using PdfDocument protectedDoc = PdfReader.Open(output, PdfDocumentOpenMode.Import);
        Assert.False(protectedDoc.SecuritySettings.PermitModifyDocument);
        Assert.False(protectedDoc.SecuritySettings.PermitAssembleDocument);
        Assert.True(protectedDoc.SecuritySettings.PermitPrint);
        Assert.Equal(expectedFullQuality, protectedDoc.SecuritySettings.PermitFullQualityPrint);
        Assert.True(protectedDoc.SecuritySettings.PermitExtractContent);
    }

    [Fact]
    public async Task ProtectAsync_CombinedProtection_RequiresPasswordAndRestrictsModification()
    {
        string source = CreateSamplePdf();
        string output = Path.Combine(_tempDir, "combinado.pdf");

        PdfProtectionResult result = await _service.ProtectAsync(new PdfProtectionOptions
        {
            SourceFilePath = source,
            OutputFilePath = output,
            LockOpening = true,
            UserPassword = "UserPass99",
            LockModification = true,
            AllowPrint = true,
            PrintQuality = PrintQuality.Low,
            AllowCopy = false
        });

        Assert.True(result.IsSuccess, result.ErrorMessage);
        Assert.Throws<PdfReaderException>(() => PdfReader.Open(output, PdfDocumentOpenMode.Import));

        using PdfDocument protectedDoc = PdfReader.Open(output, "UserPass99", PdfDocumentOpenMode.Import);
        Assert.False(protectedDoc.SecuritySettings.PermitModifyDocument);
        Assert.False(protectedDoc.SecuritySettings.PermitExtractContent);
        Assert.True(protectedDoc.SecuritySettings.PermitPrint);
        Assert.False(protectedDoc.SecuritySettings.PermitFullQualityPrint);
    }

    [Fact]
    public async Task ProtectAsync_OverwriteSourceFile_SucceedsAtomically()
    {
        string source = CreateSamplePdf("mismo-archivo.pdf");

        PdfProtectionResult result = await _service.ProtectAsync(new PdfProtectionOptions
        {
            SourceFilePath = source,
            OutputFilePath = source,
            LockOpening = true,
            UserPassword = "OverwritePass!",
            LockModification = false
        });

        Assert.True(result.IsSuccess, result.ErrorMessage);
        Assert.Throws<PdfReaderException>(() => PdfReader.Open(source, PdfDocumentOpenMode.Import));

        using PdfDocument protectedDoc = PdfReader.Open(source, "OverwritePass!", PdfDocumentOpenMode.Import);
        Assert.Equal(1, protectedDoc.PageCount);
    }
}
