using System.Diagnostics;

namespace ProtegerPdf.Desktop.Services;

public sealed class FileLauncherService : IFileLauncherService
{
    public void OpenFile(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            return;
        }

        ProcessStartInfo startInfo;
        if (OperatingSystem.IsWindows())
        {
            startInfo = new ProcessStartInfo(filePath)
            {
                UseShellExecute = true
            };
        }
        else if (OperatingSystem.IsMacOS())
        {
            startInfo = new ProcessStartInfo("open")
            {
                UseShellExecute = false
            };
            startInfo.ArgumentList.Add(filePath);
        }
        else
        {
            startInfo = new ProcessStartInfo("xdg-open")
            {
                UseShellExecute = false
            };
            startInfo.ArgumentList.Add(filePath);
        }

        Process.Start(startInfo);
    }
}
