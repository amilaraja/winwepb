using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

namespace Winwebp
{
    public class ConversionResult
    {
        public bool Success { get; set; }
        public string InputPath { get; set; } = "";
        public string OutputPath { get; set; } = "";
        public long OriginalSize { get; set; }
        public long ConvertedSize { get; set; }
        public int OriginalWidth { get; set; }
        public int OriginalHeight { get; set; }
        public int ConvertedWidth { get; set; }
        public int ConvertedHeight { get; set; }
        public string? ErrorMessage { get; set; }

        public long SizeSaved => OriginalSize - ConvertedSize;
        public double SizeSavedPercent => OriginalSize > 0 ? (SizeSaved * 100.0 / OriginalSize) : 0;
    }

    public class ImageConverter
    {
        public int Quality { get; set; } = 80;
        public bool Lossless { get; set; } = false;
        public string ResizeMode { get; set; } = "none";
        public int ResizePercentage { get; set; } = 50;
        public int MaxWidth { get; set; } = 1920;
        public int MaxHeight { get; set; } = 1080;
        public int FixedWidth { get; set; } = 800;
        public int FixedHeight { get; set; } = 600;
        public bool KeepAspectRatio { get; set; } = true;
        public string OutputMode { get; set; } = "same";
        public string CustomOutputFolder { get; set; } = "";

        public static readonly string[] SupportedExtensions = { ".png", ".jpg", ".jpeg", ".gif", ".bmp", ".tiff", ".tif" };

        private static string? _cwebpPath;
        private static string? _cwebpError;

        public static string? GetCwebpError() => _cwebpError;

        private static string GetCwebpPath()
        {
            if (_cwebpPath != null && File.Exists(_cwebpPath))
                return _cwebpPath;

            var searchPaths = new List<string>();

            // Try to find cwebp.exe next to the executable
            var exeDir = AppDomain.CurrentDomain.BaseDirectory;
            var path = Path.Combine(exeDir, "cwebp.exe");
            searchPaths.Add(path);
            if (File.Exists(path))
            {
                _cwebpPath = path;
                _cwebpError = null;
                return path;
            }

            // Try current directory
            path = Path.Combine(Directory.GetCurrentDirectory(), "cwebp.exe");
            searchPaths.Add(path);
            if (File.Exists(path))
            {
                _cwebpPath = path;
                _cwebpError = null;
                return path;
            }

            // Try parent directories (useful during development)
            var dir = exeDir;
            for (int i = 0; i < 5; i++)
            {
                var parent = Directory.GetParent(dir);
                if (parent == null) break;
                dir = parent.FullName;
                path = Path.Combine(dir, "cwebp.exe");
                searchPaths.Add(path);
                if (File.Exists(path))
                {
                    _cwebpPath = path;
                    _cwebpError = null;
                    return path;
                }
            }

            // Try PATH environment variable
            var pathEnv = Environment.GetEnvironmentVariable("PATH") ?? "";
            foreach (var pathDir in pathEnv.Split(Path.PathSeparator))
            {
                if (string.IsNullOrWhiteSpace(pathDir)) continue;
                path = Path.Combine(pathDir, "cwebp.exe");
                if (File.Exists(path))
                {
                    _cwebpPath = path;
                    _cwebpError = null;
                    return path;
                }
            }

            _cwebpError = $"cwebp.exe not found. Searched: {string.Join(", ", searchPaths.Take(3))}";
            throw new FileNotFoundException(_cwebpError);
        }

        public void ApplySettings(AppSettings settings)
        {
            Quality = settings.Quality;
            Lossless = settings.Lossless;
            ResizeMode = settings.ResizeMode;
            ResizePercentage = settings.ResizePercentage;
            MaxWidth = settings.MaxWidth;
            MaxHeight = settings.MaxHeight;
            FixedWidth = settings.FixedWidth;
            FixedHeight = settings.FixedHeight;
            KeepAspectRatio = settings.KeepAspectRatio;
            OutputMode = settings.OutputMode;
            CustomOutputFolder = settings.CustomOutputFolder;
        }

        public void ApplyPreset(Preset preset)
        {
            Quality = preset.Quality;
            Lossless = preset.Lossless;
            ResizeMode = preset.ResizeMode;
            ResizePercentage = preset.ResizePercentage;
            MaxWidth = preset.MaxWidth;
            MaxHeight = preset.MaxHeight;
            FixedWidth = preset.FixedWidth;
            FixedHeight = preset.FixedHeight;
            KeepAspectRatio = preset.KeepAspectRatio;
        }

        public static bool IsSupported(string filePath)
        {
            var ext = Path.GetExtension(filePath).ToLowerInvariant();
            return Array.Exists(SupportedExtensions, e => e == ext);
        }

        public string GetOutputPath(string inputPath)
        {
            var inputDir = Path.GetDirectoryName(inputPath) ?? "";
            var baseName = Path.GetFileNameWithoutExtension(inputPath);

            string outputDir = OutputMode switch
            {
                "subfolder" => Path.Combine(inputDir, "webp"),
                "custom" when !string.IsNullOrEmpty(CustomOutputFolder) => CustomOutputFolder,
                _ => inputDir
            };

            if (!Directory.Exists(outputDir))
                Directory.CreateDirectory(outputDir);

            var outputPath = Path.Combine(outputDir, baseName + ".webp");
            if (File.Exists(outputPath))
            {
                int counter = 2;
                while (File.Exists(Path.Combine(outputDir, $"{baseName} ({counter}).webp")))
                    counter++;
                outputPath = Path.Combine(outputDir, $"{baseName} ({counter}).webp");
            }

            return outputPath;
        }

        public (int width, int height) CalculateNewSize(int origWidth, int origHeight)
        {
            switch (ResizeMode)
            {
                case "percentage":
                    var factor = ResizePercentage / 100.0;
                    return (Math.Max(1, (int)(origWidth * factor)), Math.Max(1, (int)(origHeight * factor)));

                case "max_width":
                    if (origWidth <= MaxWidth) return (origWidth, origHeight);
                    var ratioW = (double)MaxWidth / origWidth;
                    return (MaxWidth, Math.Max(1, (int)(origHeight * ratioW)));

                case "max_height":
                    if (origHeight <= MaxHeight) return (origWidth, origHeight);
                    var ratioH = (double)MaxHeight / origHeight;
                    return (Math.Max(1, (int)(origWidth * ratioH)), MaxHeight);

                case "fixed":
                    if (KeepAspectRatio)
                    {
                        var ratioFw = (double)FixedWidth / origWidth;
                        var ratioFh = (double)FixedHeight / origHeight;
                        var ratio = Math.Min(ratioFw, ratioFh);
                        return (Math.Max(1, (int)(origWidth * ratio)), Math.Max(1, (int)(origHeight * ratio)));
                    }
                    return (FixedWidth, FixedHeight);

                default:
                    return (origWidth, origHeight);
            }
        }

        private Bitmap ResizeImage(Image source, int newWidth, int newHeight)
        {
            var destRect = new Rectangle(0, 0, newWidth, newHeight);
            var destImage = new Bitmap(newWidth, newHeight, PixelFormat.Format32bppArgb);

            destImage.SetResolution(source.HorizontalResolution, source.VerticalResolution);

            using (var graphics = Graphics.FromImage(destImage))
            {
                graphics.CompositingMode = CompositingMode.SourceCopy;
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                using var wrapMode = new ImageAttributes();
                wrapMode.SetWrapMode(WrapMode.TileFlipXY);
                graphics.DrawImage(source, destRect, 0, 0, source.Width, source.Height, GraphicsUnit.Pixel, wrapMode);
            }

            return destImage;
        }

        public bool ConvertToWebP(string inputPath, out ConversionResult result)
        {
            result = new ConversionResult { InputPath = inputPath };

            try
            {
                if (!File.Exists(inputPath))
                {
                    result.ErrorMessage = "File not found";
                    return false;
                }

                if (!IsSupported(inputPath))
                {
                    result.ErrorMessage = "Unsupported format";
                    return false;
                }

                result.OriginalSize = new FileInfo(inputPath).Length;

                // Get image dimensions
                using (var sourceImage = Image.FromFile(inputPath))
                {
                    result.OriginalWidth = sourceImage.Width;
                    result.OriginalHeight = sourceImage.Height;
                }

                var (newWidth, newHeight) = CalculateNewSize(result.OriginalWidth, result.OriginalHeight);
                result.ConvertedWidth = newWidth;
                result.ConvertedHeight = newHeight;

                var outputPath = GetOutputPath(inputPath);
                result.OutputPath = outputPath;

                // Check if we need to resize
                bool needsResize = newWidth != result.OriginalWidth || newHeight != result.OriginalHeight;
                string tempResizedPath = "";

                try
                {
                    string inputForCwebp = inputPath;

                    if (needsResize)
                    {
                        // Resize the image first and save to temp file
                        using var sourceImage = Image.FromFile(inputPath);
                        using var resized = ResizeImage(sourceImage, newWidth, newHeight);
                        tempResizedPath = Path.Combine(Path.GetTempPath(), $"winwebp_temp_{Guid.NewGuid()}.png");
                        resized.Save(tempResizedPath, ImageFormat.Png);
                        inputForCwebp = tempResizedPath;
                    }

                    // Use cwebp.exe to convert to WebP
                    var cwebpPath = GetCwebpPath();
                    var args = BuildCwebpArguments(inputForCwebp, outputPath);

                    var startInfo = new ProcessStartInfo
                    {
                        FileName = cwebpPath,
                        Arguments = args,
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true
                    };

                    using var process = Process.Start(startInfo);
                    if (process == null)
                    {
                        result.ErrorMessage = "Failed to start cwebp.exe";
                        return false;
                    }

                    var stderr = process.StandardError.ReadToEnd();
                    process.WaitForExit();

                    if (process.ExitCode != 0)
                    {
                        result.ErrorMessage = $"cwebp error: {stderr}";
                        return false;
                    }

                    if (!File.Exists(outputPath))
                    {
                        result.ErrorMessage = "Output file was not created";
                        return false;
                    }

                    result.ConvertedSize = new FileInfo(outputPath).Length;
                    result.Success = true;
                    return true;
                }
                finally
                {
                    // Clean up temp file
                    if (!string.IsNullOrEmpty(tempResizedPath) && File.Exists(tempResizedPath))
                    {
                        try { File.Delete(tempResizedPath); } catch { }
                    }
                }
            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
                return false;
            }
        }

        private string BuildCwebpArguments(string inputPath, string outputPath)
        {
            var args = new System.Text.StringBuilder();

            if (Lossless)
            {
                args.Append("-lossless ");
            }
            else
            {
                args.Append($"-q {Quality} ");
            }

            // Use alpha compression
            args.Append("-alpha_q 100 ");

            // Quiet mode
            args.Append("-quiet ");

            // Input and output
            args.Append($"\"{inputPath}\" -o \"{outputPath}\"");

            return args.ToString();
        }
    }

    public static class FileSizeHelper
    {
        public static string FormatSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
            if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024.0 * 1024):F2} MB";
            return $"{bytes / (1024.0 * 1024 * 1024):F2} GB";
        }
    }
}
