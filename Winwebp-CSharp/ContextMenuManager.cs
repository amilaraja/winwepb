using System;
using System.Diagnostics;
using System.IO;
using System.Security.Principal;
using Microsoft.Win32;

namespace Winwebp
{
    public static class ContextMenuManager
    {
        private const string MenuName = "Convert to WebP with Winwebp";
        private static readonly string[] ImageExtensions = { ".png", ".jpg", ".jpeg", ".gif", ".bmp", ".tiff", ".tif" };

        public static bool IsAdministrator()
        {
            using var identity = WindowsIdentity.GetCurrent();
            var principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }

        public static bool IsContextMenuRegistered()
        {
            try
            {
                // Check if any of the image extensions have our context menu
                using var key = Registry.ClassesRoot.OpenSubKey(@"SystemFileAssociations\.png\shell\WinwebpConvert");
                return key != null;
            }
            catch
            {
                return false;
            }
        }

        public static bool RegisterContextMenu()
        {
            try
            {
                var exePath = Process.GetCurrentProcess().MainModule?.FileName;
                if (string.IsNullOrEmpty(exePath))
                {
                    // Fallback to assembly location
                    exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
                    if (exePath.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
                    {
                        exePath = Path.ChangeExtension(exePath, ".exe");
                    }
                }

                foreach (var ext in ImageExtensions)
                {
                    RegisterForExtension(ext, exePath);
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    $"Failed to register context menu: {ex.Message}\n\nTry running the application as Administrator.",
                    "Registration Failed",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
                return false;
            }
        }

        private static void RegisterForExtension(string extension, string exePath)
        {
            // Register under SystemFileAssociations for better compatibility
            var keyPath = $@"SystemFileAssociations\{extension}\shell\WinwebpConvert";

            using (var key = Registry.ClassesRoot.CreateSubKey(keyPath))
            {
                if (key != null)
                {
                    key.SetValue("", MenuName);
                    key.SetValue("Icon", $"\"{exePath}\",0");
                    key.SetValue("Position", "Top");
                }
            }

            using (var commandKey = Registry.ClassesRoot.CreateSubKey($@"{keyPath}\command"))
            {
                if (commandKey != null)
                {
                    commandKey.SetValue("", $"\"{exePath}\" --silent --notify \"%1\"");
                }
            }
        }

        public static bool UnregisterContextMenu()
        {
            try
            {
                foreach (var ext in ImageExtensions)
                {
                    UnregisterForExtension(ext);
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    $"Failed to unregister context menu: {ex.Message}\n\nTry running the application as Administrator.",
                    "Unregistration Failed",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
                return false;
            }
        }

        private static void UnregisterForExtension(string extension)
        {
            var keyPath = $@"SystemFileAssociations\{extension}\shell\WinwebpConvert";

            try
            {
                Registry.ClassesRoot.DeleteSubKeyTree(keyPath, false);
            }
            catch
            {
                // Ignore if key doesn't exist
            }
        }

        public static void RestartAsAdmin(string[] args)
        {
            var exePath = Process.GetCurrentProcess().MainModule?.FileName;
            if (string.IsNullOrEmpty(exePath)) return;

            var startInfo = new ProcessStartInfo
            {
                FileName = exePath,
                Arguments = string.Join(" ", args),
                UseShellExecute = true,
                Verb = "runas"
            };

            try
            {
                Process.Start(startInfo);
                Environment.Exit(0);
            }
            catch
            {
                // User cancelled UAC prompt
            }
        }
    }
}
