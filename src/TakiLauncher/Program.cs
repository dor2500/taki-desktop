using System.Diagnostics;
using System.Reflection;

namespace TakiLauncher;

internal static class Program
{
    private const string AppFolderName = "TakiDesktop";
    private const string RuffleVersion = "v0.8.0";

    [STAThread]
    private static int Main()
    {
        try
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string runtimeDir = Path.Combine(localAppData, AppFolderName, RuffleVersion);
            string savesDir = Path.Combine(localAppData, AppFolderName, "saves");

            Directory.CreateDirectory(runtimeDir);
            Directory.CreateDirectory(savesDir);

            string rufflePath = Path.Combine(runtimeDir, "ruffle.exe");
            string swfPath = Path.Combine(runtimeDir, "taki.swf");

            ExtractResourceIfChanged("TakiLauncher.ruffle.exe", rufflePath);
            ExtractResourceIfChanged("TakiLauncher.taki.swf", swfPath);

            var startInfo = new ProcessStartInfo
            {
                FileName = rufflePath,
                WorkingDirectory = runtimeDir,
                UseShellExecute = false
            };

            startInfo.ArgumentList.Add("--no-gui");
            startInfo.ArgumentList.Add("--width");
            startInfo.ArgumentList.Add("1004");
            startInfo.ArgumentList.Add("--height");
            startInfo.ArgumentList.Add("623");
            startInfo.ArgumentList.Add("--scale");
            startInfo.ArgumentList.Add("show-all");
            startInfo.ArgumentList.Add("--save-directory");
            startInfo.ArgumentList.Add(savesDir);
            startInfo.ArgumentList.Add(swfPath);

            using Process? process = Process.Start(startInfo);
            if (process is null)
            {
                return 1;
            }

            process.WaitForExit();
            return process.ExitCode;
        }
        catch (Exception ex)
        {
            string logDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                AppFolderName
            );
            Directory.CreateDirectory(logDir);
            File.WriteAllText(Path.Combine(logDir, "last-error.log"), ex.ToString());
            return 1;
        }
    }

    /// <summary>
    /// Extracts an embedded resource to disk if the destination file is missing or has a different size.
    /// </summary>
    private static void ExtractResourceIfChanged(string resourceName, string targetPath)
    {
        Assembly assembly = Assembly.GetExecutingAssembly();
        using Stream resourceStream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Missing embedded resource: {resourceName}");

        if (File.Exists(targetPath) && new FileInfo(targetPath).Length == resourceStream.Length)
        {
            return;
        }

        string tempPath = targetPath + ".tmp";
        using (FileStream fileStream = File.Create(tempPath))
        {
            resourceStream.CopyTo(fileStream);
        }

        File.Move(tempPath, targetPath, overwrite: true);
    }
}
