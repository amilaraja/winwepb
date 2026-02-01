using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace Winwebp
{
    static class Program
    {
        private const string MutexName = "Global\\WinwebpSingleInstance";
        private const string PipeName = "WinwebpFilePipe";

        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetHighDpiMode(HighDpiMode.SystemAware);

            // Check if app has expired
            if (UpdateChecker.IsExpired())
            {
                UpdateChecker.ShowExpiredMessage();
                UpdateChecker.OpenReleasesPage();
                return;
            }

            // Show expiry warning if less than 30 days remaining
            UpdateChecker.ShowExpiryWarning();

            // Handle command line arguments for context menu integration
            if (args.Length > 0)
            {
                // Handle context menu registration/unregistration
                if (Array.Exists(args, a => a == "--register-context-menu"))
                {
                    if (ContextMenuManager.RegisterContextMenu())
                    {
                        var settings = AppSettings.Load();
                        settings.ContextMenuEnabled = true;
                        settings.Save();
                        MessageBox.Show(
                            "Context menu integration enabled!\n\nYou can now right-click on image files (PNG, JPG, GIF, BMP, TIFF) and select \"Convert to WebP with Winwebp\".",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    return;
                }

                if (Array.Exists(args, a => a == "--unregister-context-menu"))
                {
                    if (ContextMenuManager.UnregisterContextMenu())
                    {
                        var settings = AppSettings.Load();
                        settings.ContextMenuEnabled = false;
                        settings.Save();
                        MessageBox.Show(
                            "Context menu integration removed.",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    return;
                }

                bool silent = false;
                bool notify = false;
                var files = new List<string>();

                foreach (var arg in args)
                {
                    if (arg == "--silent" || arg == "-s") silent = true;
                    else if (arg == "--notify" || arg == "-n") notify = true;
                    else if (File.Exists(arg)) files.Add(arg);
                }

                if (silent && files.Count > 0)
                {
                    // Silent conversion mode
                    var converter = new ImageConverter();
                    var settings = AppSettings.Load();
                    converter.ApplySettings(settings);

                    int success = 0;
                    foreach (var file in files)
                    {
                        if (converter.ConvertToWebP(file, out _)) success++;
                    }

                    if (notify)
                    {
                        var icon = new NotifyIcon { Visible = true, Icon = System.Drawing.SystemIcons.Information };
                        icon.ShowBalloonTip(3000, "Winwebp", $"Converted {success} of {files.Count} files", ToolTipIcon.Info);
                        Thread.Sleep(3500);
                        icon.Dispose();
                    }
                    return;
                }
            }

            // Single-instance gate
            using var mutex = new Mutex(true, MutexName, out bool createdNew);

            if (!createdNew)
            {
                // Another instance is already running — send file paths via pipe and exit
                SendFilesToExistingInstance(args);
                return;
            }

            var mainForm = new MainForm(args);
            StartPipeServer(mainForm);
            Application.Run(mainForm);
        }

        private static void SendFilesToExistingInstance(string[] args)
        {
            var files = args.Where(a => File.Exists(a) && ImageConverter.IsSupported(a)).ToList();
            if (files.Count == 0) return;

            try
            {
                using var client = new NamedPipeClientStream(".", PipeName, PipeDirection.Out);
                client.Connect(3000); // 3 second timeout

                using var writer = new StreamWriter(client) { AutoFlush = true };
                foreach (var file in files)
                {
                    writer.WriteLine(file);
                }
            }
            catch
            {
                // If pipe connection fails, fall through silently
            }
        }

        private static void StartPipeServer(MainForm mainForm)
        {
            var serverThread = new Thread(() => PipeServerLoop(mainForm))
            {
                IsBackground = true,
                Name = "WinwebpPipeServer"
            };
            serverThread.Start();
        }

        private static void PipeServerLoop(MainForm mainForm)
        {
            while (true)
            {
                try
                {
                    using var server = new NamedPipeServerStream(PipeName, PipeDirection.In);
                    server.WaitForConnection();

                    using var reader = new StreamReader(server);
                    var files = new List<string>();

                    string? line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (!string.IsNullOrWhiteSpace(line) && File.Exists(line))
                            files.Add(line);
                    }

                    if (files.Count > 0)
                    {
                        mainForm.ReceiveFiles(files);
                    }
                }
                catch
                {
                    // If the pipe breaks, restart the loop
                }
            }
        }
    }
}
