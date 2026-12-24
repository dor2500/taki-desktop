using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;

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
            // Hebrew UI texts the game loads at runtime (the original server used to serve this file).
            ExtractResourceIfChanged("TakiLauncher.info.xml", Path.Combine(runtimeDir, "info.xml"));

            var startInfo = new ProcessStartInfo
            {
                FileName = rufflePath,
                WorkingDirectory = runtimeDir,
                UseShellExecute = false
            };

            (int width, int height) = GetWindowSize();

            startInfo.ArgumentList.Add("--no-gui");
            startInfo.ArgumentList.Add("--width");
            startInfo.ArgumentList.Add(width.ToString());
            startInfo.ArgumentList.Add("--height");
            startInfo.ArgumentList.Add(height.ToString());
            startInfo.ArgumentList.Add("--scale");
            startInfo.ArgumentList.Add("show-all");
            // Vector content is re-rasterized at the window size; best quality = 4x AA + high-quality bitmap downsampling.
            startInfo.ArgumentList.Add("--quality");
            startInfo.ArgumentList.Add("best");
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

    [DllImport("user32.dll")]
    private static extern int GetSystemMetrics(int nIndex);

    private const int SM_CXSCREEN = 0;
    private const int SM_CYSCREEN = 1;
    private const int BaseWidth = 1004;
    private const int BaseHeight = 623;

    /// <summary>
    /// Returns a 16:9-ish window size that fills the primary monitor as far as 4K (3840x2160),
    /// keeping the original 1004x623 aspect ratio. Falls back to the original size if the screen is unknown.
    /// </summary>
    private static (int Width, int Height) GetWindowSize()
    {
        int screenW = GetSystemMetrics(SM_CXSCREEN);
        int screenH = GetSystemMetrics(SM_CYSCREEN);
        if (screenW <= 0 || screenH <= 0)
        {
            return (BaseWidth, BaseHeight);
        }

        // Use the largest window of the original aspect ratio that fits the screen, capped at 4K.
        double aspect = (double)BaseWidth / BaseHeight;
        int maxW = Math.Min(screenW, 3840);
        int maxH = Math.Min(screenH, 2160);
        int w = maxW;
        int h = (int)Math.Round(w / aspect);
        if (h > maxH)
        {
            h = maxH;
            w = (int)Math.Round(h * aspect);
        }
        return (w, h);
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
