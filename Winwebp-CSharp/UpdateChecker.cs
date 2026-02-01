using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Winwebp
{
    public class UpdateChecker
    {
        private const string GitHubApiUrl = "https://api.github.com/repos/amilaraja/winwepb/releases/latest";
        private const string ReleasesUrl = "https://github.com/amilaraja/winwepb/releases/latest";

        // Expiry date - 1 year from build date
        private static readonly DateTime ExpiryDate = new DateTime(2027, 1, 25);

        public static string CurrentVersion => Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "1.0.0";

        public static bool IsExpired()
        {
            return DateTime.Now > ExpiryDate;
        }

        public static int DaysUntilExpiry()
        {
            var remaining = ExpiryDate - DateTime.Now;
            return Math.Max(0, (int)remaining.TotalDays);
        }

        public static void ShowExpiryWarning()
        {
            int days = DaysUntilExpiry();
            if (days <= 30 && days > 0)
            {
                MessageBox.Show(
                    $"This version of Winwebp will expire in {days} days.\n\n" +
                    "Please check for updates to continue using the application.",
                    "Expiry Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        public static void ShowExpiredMessage()
        {
            MessageBox.Show(
                "This version of Winwebp has expired.\n\n" +
                "Please download the latest version from:\n" +
                ReleasesUrl,
                "Version Expired",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        public static async Task<UpdateInfo?> CheckForUpdatesAsync()
        {
            try
            {
                using var client = new HttpClient();
                client.Timeout = TimeSpan.FromSeconds(10);
                client.DefaultRequestHeaders.Add("User-Agent", "Winwebp-UpdateChecker");

                var json = await client.GetStringAsync(GitHubApiUrl);
                return ParseReleaseJson(json);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Silent check — returns UpdateInfo only when a newer version exists, null otherwise.
        /// </summary>
        public static async Task<UpdateInfo?> CheckForUpdatesQuietlyAsync()
        {
            try
            {
                var info = await CheckForUpdatesAsync();
                if (info != null && IsNewerVersion(info.Version))
                    return info;
                return null;
            }
            catch
            {
                return null;
            }
        }

        private static UpdateInfo? ParseReleaseJson(string json)
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var tagName = root.GetProperty("tag_name").GetString() ?? "";
            var version = tagName.TrimStart('v');

            var body = root.TryGetProperty("body", out var bodyEl) ? bodyEl.GetString() ?? "" : "";
            var publishedAt = root.TryGetProperty("published_at", out var pubEl) && pubEl.TryGetDateTime(out var dt)
                ? dt
                : DateTime.MinValue;

            string downloadUrl = "";
            if (root.TryGetProperty("assets", out var assets))
            {
                foreach (var asset in assets.EnumerateArray())
                {
                    var name = asset.GetProperty("name").GetString() ?? "";
                    if (name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                    {
                        downloadUrl = asset.GetProperty("browser_download_url").GetString() ?? "";
                        break;
                    }
                }
            }

            return new UpdateInfo
            {
                Version = version,
                DownloadUrl = downloadUrl,
                ReleaseNotes = body,
                ReleaseDate = publishedAt
            };
        }

        public static bool IsNewerVersion(string remoteVersion)
        {
            try
            {
                var current = new Version(CurrentVersion);
                var remote = new Version(remoteVersion);
                return remote > current;
            }
            catch
            {
                return false;
            }
        }

        public static async Task<bool> DownloadAndInstallUpdateAsync(string downloadUrl, IProgress<int>? progress = null)
        {
            try
            {
                string tempPath = Path.Combine(Path.GetTempPath(), "Winwebp_Update");
                Directory.CreateDirectory(tempPath);

                string installerPath = Path.Combine(tempPath, "Winwebp-Setup.exe");

                using var client = new HttpClient();
                client.Timeout = TimeSpan.FromMinutes(5);

                using var response = await client.GetAsync(downloadUrl, HttpCompletionOption.ResponseHeadersRead);
                response.EnsureSuccessStatusCode();

                var totalBytes = response.Content.Headers.ContentLength ?? -1;
                var downloadedBytes = 0L;

                using var contentStream = await response.Content.ReadAsStreamAsync();
                using var fileStream = new FileStream(installerPath, FileMode.Create, FileAccess.Write, FileShare.None);

                var buffer = new byte[8192];
                int bytesRead;

                while ((bytesRead = await contentStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                {
                    await fileStream.WriteAsync(buffer, 0, bytesRead);
                    downloadedBytes += bytesRead;

                    if (totalBytes > 0)
                    {
                        progress?.Report((int)(downloadedBytes * 100 / totalBytes));
                    }
                }

                fileStream.Close();

                // Launch installer and exit
                Process.Start(new ProcessStartInfo
                {
                    FileName = installerPath,
                    UseShellExecute = true
                });

                return true;
            }
            catch
            {
                return false;
            }
        }

        public static void OpenReleasesPage()
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = ReleasesUrl,
                    UseShellExecute = true
                });
            }
            catch { }
        }
    }

    public class UpdateInfo
    {
        public string Version { get; set; } = "";
        public string DownloadUrl { get; set; } = "";
        public string ReleaseNotes { get; set; } = "";
        public DateTime ReleaseDate { get; set; }
    }
}
