using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Winwebp.Controls;

namespace Winwebp
{
    public partial class MainForm : Form
    {
        private readonly AppSettings _settings;
        private readonly PresetManager _presetManager;
        private readonly ImageConverter _converter;
        private readonly List<string> _files = new();
        private readonly Dictionary<string, ConversionResult> _results = new();

        // Theme colors
        private static readonly Color PrimaryGreen = Color.FromArgb(76, 175, 80);
        private static readonly Color LightGreen = Color.FromArgb(232, 245, 233);
        private static readonly Color BackgroundStart = Color.FromArgb(200, 230, 210);
        private static readonly Color BackgroundEnd = Color.FromArgb(180, 220, 200);
        private static readonly Color TextDark = Color.FromArgb(60, 70, 60);
        private static readonly Color TextMuted = Color.FromArgb(100, 120, 100);

        // Controls
        private RoundedPanel _workspacePanel = null!;
        private RoundedPanel _settingsPanel = null!;
        private DropZonePanel _dropZone = null!;
        private ModernListView _fileList = null!;
        private ModernSlider _qualitySlider = null!;
        private SmoothLabel _qualityLabel = null!;
        private ModernComboBox _dimensionsCombo = null!;
        private Panel _dimensionsOptions = null!;
        private ModernNumericInput _maxWidthInput = null!;
        private ModernNumericInput _maxHeightInput = null!;
        private ModernNumericInput _fixedWidthInput = null!;
        private ModernNumericInput _fixedHeightInput = null!;
        private ModernNumericInput _percentageInput = null!;
        private ToggleSwitch _aspectRatioToggle = null!;
        private ModernButton _convertBtn = null!;
        private SmoothLabel _statusLabel = null!;
        private ModernButton _settingsBtn = null!;
        private bool _loadingPreset = false;
        private Panel _updateBanner = null!;

        public MainForm(string[] args)
        {
            _settings = AppSettings.Load();
            _presetManager = new PresetManager();
            _converter = new ImageConverter();

            InitializeComponent();
            LoadSettings();

            // Auto-register context menu on first launch
            if (!_settings.ContextMenuEnabled && !ContextMenuManager.IsContextMenuRegistered())
            {
                TryAutoRegisterContextMenu();
            }

            if (args.Length > 0)
            {
                var files = args.Where(f => File.Exists(f) && ImageConverter.IsSupported(f)).ToList();
                if (files.Count > 0) AddFiles(files);
            }
        }

        private void TryAutoRegisterContextMenu()
        {
            // Try to register silently if we have admin rights, otherwise skip
            if (ContextMenuManager.IsAdministrator())
            {
                if (ContextMenuManager.RegisterContextMenu())
                {
                    _settings.ContextMenuEnabled = true;
                    _settings.Save();
                }
            }
        }

        private void InitializeComponent()
        {
            Text = "Winwebp - Modern Converter";
            Size = new Size(Math.Max(_settings.WindowWidth, 950), Math.Max(_settings.WindowHeight, 550));
            MinimumSize = new Size(950, 550);
            StartPosition = _settings.WindowX >= 0 ? FormStartPosition.Manual : FormStartPosition.CenterScreen;
            if (_settings.WindowX >= 0) Location = new Point(_settings.WindowX, _settings.WindowY);
            FormBorderStyle = FormBorderStyle.Sizable;
            Font = new Font("Segoe UI", 9F);
            DoubleBuffered = true;

            // Custom paint for gradient background
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
            Paint += MainForm_Paint;

            // Main layout container
            var mainContainer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = Color.Transparent
            };

            // Create the two-panel layout
            CreateLayout(mainContainer);

            // Update banner — green bar, initially hidden
            _updateBanner = new Panel
            {
                Height = 36,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(76, 175, 80),
                Visible = false,
                Padding = new Padding(12, 0, 8, 0)
            };

            var bannerLabel = new Label
            {
                Name = "bannerLabel",
                Text = "",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(12, 9),
                BackColor = Color.Transparent
            };
            _updateBanner.Controls.Add(bannerLabel);

            var bannerDownload = new LinkLabel
            {
                Name = "bannerDownload",
                Text = "Download",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(300, 9),
                LinkColor = Color.White,
                ActiveLinkColor = Color.FromArgb(220, 255, 220),
                BackColor = Color.Transparent
            };
            bannerDownload.Click += (s, e) => UpdateChecker.OpenReleasesPage();
            _updateBanner.Controls.Add(bannerDownload);

            var bannerDismiss = new Label
            {
                Text = "\u2716",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(_updateBanner.Width - 28, 7),
                BackColor = Color.Transparent
            };
            bannerDismiss.Click += (s, e) => _updateBanner.Visible = false;
            _updateBanner.Controls.Add(bannerDismiss);

            Controls.Add(_updateBanner);
            Controls.Add(mainContainer);

            FormClosing += (s, e) => SaveSettings();
            Shown += MainForm_Shown;
        }

        private void MainForm_Paint(object? sender, PaintEventArgs e)
        {
            using var brush = new LinearGradientBrush(
                ClientRectangle,
                BackgroundStart,
                BackgroundEnd,
                LinearGradientMode.ForwardDiagonal);
            e.Graphics.FillRectangle(brush, ClientRectangle);
        }

        private void CreateLayout(Panel container)
        {
            // Title bar area
            var titlePanel = new Panel
            {
                Height = 40,
                Dock = DockStyle.Top,
                BackColor = Color.Transparent
            };

            var titleLabel = new SmoothLabel
            {
                Text = "Winwebp - Modern Converter",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = TextDark,
                AutoSize = true,
                Location = new Point(10, 10),
                BackColor = Color.Transparent
            };
            titlePanel.Controls.Add(titleLabel);

            // Settings button (gear icon) in top right
            _settingsBtn = new ModernButton
            {
                Text = "\u2699",  // Gear unicode character
                Font = new Font("Segoe UI", 14),
                Size = new Size(36, 36),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(container.Width - 56, 2),
                ButtonColor = Color.FromArgb(120, 150, 120),
                HoverColor = Color.FromArgb(100, 130, 100),
                PressColor = Color.FromArgb(80, 110, 80)
            };
            _settingsBtn.Click += SettingsBtn_Click;
            titlePanel.Controls.Add(_settingsBtn);

            // Content area
            var contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 10, 0, 0)
            };

            // Two-column layout
            _workspacePanel = new RoundedPanel
            {
                Dock = DockStyle.Fill,
                BorderRadius = 16,
                Padding = new Padding(20),
                Margin = new Padding(0, 0, 10, 0)
            };

            _settingsPanel = new RoundedPanel
            {
                Width = 320,
                Dock = DockStyle.Right,
                BorderRadius = 16,
                Padding = new Padding(24),
                Margin = new Padding(10, 0, 0, 0)
            };

            CreateWorkspaceContent();
            CreateSettingsContent();

            contentPanel.Controls.Add(_workspacePanel);
            contentPanel.Controls.Add(_settingsPanel);

            container.Controls.Add(contentPanel);
            container.Controls.Add(titlePanel);
        }

        private void CreateWorkspaceContent()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 1,
                BackColor = Color.Transparent
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 130));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // Header
            var headerLabel = new SmoothLabel
            {
                Text = "Workspace",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = TextDark,
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };
            layout.Controls.Add(headerLabel, 0, 0);

            // Drop zone
            _dropZone = new DropZonePanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 5, 0, 10)
            };
            _dropZone.Click += (s, e) => BrowseFiles();
            _dropZone.DragDrop += DropZone_DragDrop;
            layout.Controls.Add(_dropZone, 0, 1);

            // File list area
            var fileListContainer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };

            // File list header
            var listHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 30,
                BackColor = Color.FromArgb(245, 250, 245)
            };

            _fileList = new ModernListView
            {
                Dock = DockStyle.Fill
            };
            _fileList.Columns.Add("File Name", 180);
            _fileList.Columns.Add("Original", 80);
            _fileList.Columns.Add("New Size", 80);
            _fileList.Columns.Add("Status", 80);
            _fileList.KeyDown += (s, e) => { if (e.KeyCode == Keys.Delete) RemoveSelectedFiles(); };

            fileListContainer.Controls.Add(_fileList);
            layout.Controls.Add(fileListContainer, 0, 2);

            _workspacePanel.Controls.Add(layout);
        }

        private void CreateSettingsContent()
        {
            var layout = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                AutoScroll = false
            };

            int y = 0;

            // Header
            var headerLabel = new SmoothLabel
            {
                Text = "Convert",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = TextDark,
                Location = new Point(0, y),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            layout.Controls.Add(headerLabel);
            y += 45;

            // QUALITY Section
            var qualitySectionLabel = new SmoothLabel
            {
                Text = "QUALITY",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = TextMuted,
                Location = new Point(0, y),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            layout.Controls.Add(qualitySectionLabel);

            _qualityLabel = new SmoothLabel
            {
                Text = "80%",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = PrimaryGreen,
                Location = new Point(230, y),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            layout.Controls.Add(_qualityLabel);
            y += 25;

            _qualitySlider = new ModernSlider
            {
                Location = new Point(0, y),
                Width = 270,
                Height = 8,
                Value = 80,
                Minimum = 1,
                Maximum = 100
            };
            _qualitySlider.ValueChanged += (s, e) => _qualityLabel.Text = $"{_qualitySlider.Value}%";
            layout.Controls.Add(_qualitySlider);
            y += 45;

            // DIMENSIONS Section
            var dimensionsSectionLabel = new SmoothLabel
            {
                Text = "DIMENSIONS",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = TextMuted,
                Location = new Point(0, y),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            layout.Controls.Add(dimensionsSectionLabel);
            y += 25;

            _dimensionsCombo = new ModernComboBox
            {
                Location = new Point(0, y),
                Width = 270,
                Height = 32
            };
            _dimensionsCombo.Items.AddRange(new object[]
            {
                "Keep original size",
                "Scale by percentage",
                "Limit by max width",
                "Limit by max height",
                "Fixed dimensions"
            });
            _dimensionsCombo.SelectedIndex = 0;
            _dimensionsCombo.SelectedIndexChanged += DimensionsCombo_Changed;
            layout.Controls.Add(_dimensionsCombo);
            y += 40;

            // Dimensions options container
            _dimensionsOptions = new Panel
            {
                Location = new Point(0, y),
                Size = new Size(270, 35),
                BackColor = Color.Transparent
            };
            CreateDimensionInputs();
            layout.Controls.Add(_dimensionsOptions);
            y += 40;

            // Aspect ratio toggle
            var aspectLabel = new SmoothLabel
            {
                Text = "Maintain aspect ratio",
                Font = new Font("Segoe UI", 10),
                ForeColor = TextDark,
                Location = new Point(0, y + 2),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            layout.Controls.Add(aspectLabel);

            _aspectRatioToggle = new ToggleSwitch
            {
                Location = new Point(226, y),
                Checked = true
            };
            layout.Controls.Add(_aspectRatioToggle);
            y += 55;

            // Convert button
            _convertBtn = new ModernButton
            {
                Text = "CONVERT TO WEBP",
                Location = new Point(0, y),
                Size = new Size(270, 48),
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            _convertBtn.Click += ConvertBtn_Click;
            layout.Controls.Add(_convertBtn);
            y += 60;

            // Status label
            _statusLabel = new SmoothLabel
            {
                Text = "Ready",
                Font = new Font("Segoe UI", 9),
                ForeColor = TextMuted,
                Location = new Point(0, y),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            layout.Controls.Add(_statusLabel);
            y += 40;

            // Version and Update section
            var versionLabel = new SmoothLabel
            {
                Text = $"v{UpdateChecker.CurrentVersion}",
                Font = new Font("Segoe UI", 8),
                ForeColor = TextMuted,
                Location = new Point(0, y),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            layout.Controls.Add(versionLabel);

            var checkUpdateLink = new LinkLabel
            {
                Text = "Check for updates",
                Font = new Font("Segoe UI", 8),
                Location = new Point(55, y),
                AutoSize = true,
                LinkColor = PrimaryGreen,
                ActiveLinkColor = Color.FromArgb(56, 142, 60),
                BackColor = Color.Transparent
            };
            checkUpdateLink.Click += CheckUpdateLink_Click;
            layout.Controls.Add(checkUpdateLink);
            y += 20;

            // Expiry info
            int daysLeft = UpdateChecker.DaysUntilExpiry();
            var expiryLabel = new SmoothLabel
            {
                Text = daysLeft > 365 ? "" : $"License expires in {daysLeft} days",
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = daysLeft <= 30 ? Color.FromArgb(200, 100, 100) : TextMuted,
                Location = new Point(0, y),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            layout.Controls.Add(expiryLabel);

            _settingsPanel.Controls.Add(layout);
        }

        private SmoothLabel? _dimensionLabel;
        private SmoothLabel? _dimensionLabel2;

        private void CreateDimensionInputs()
        {
            // Percentage input
            _percentageInput = new ModernNumericInput
            {
                Location = new Point(0, 0),
                Width = 70,
                Minimum = 1,
                Maximum = 100,
                Value = 50,
                Visible = false
            };
            _dimensionsOptions.Controls.Add(_percentageInput);

            // Max width input
            _maxWidthInput = new ModernNumericInput
            {
                Location = new Point(80, 0),
                Width = 90,
                Minimum = 1,
                Maximum = 10000,
                Value = 1920,
                Visible = false
            };
            _dimensionsOptions.Controls.Add(_maxWidthInput);

            // Max height input
            _maxHeightInput = new ModernNumericInput
            {
                Location = new Point(80, 0),
                Width = 90,
                Minimum = 1,
                Maximum = 10000,
                Value = 1080,
                Visible = false
            };
            _dimensionsOptions.Controls.Add(_maxHeightInput);

            // Fixed width input
            _fixedWidthInput = new ModernNumericInput
            {
                Location = new Point(0, 0),
                Width = 80,
                Minimum = 1,
                Maximum = 10000,
                Value = 800,
                Visible = false
            };
            _dimensionsOptions.Controls.Add(_fixedWidthInput);

            // Fixed height input
            _fixedHeightInput = new ModernNumericInput
            {
                Location = new Point(110, 0),
                Width = 80,
                Minimum = 1,
                Maximum = 10000,
                Value = 600,
                Visible = false
            };
            _dimensionsOptions.Controls.Add(_fixedHeightInput);

            // Reusable labels
            _dimensionLabel = new SmoothLabel
            {
                Font = new Font("Segoe UI", 9),
                ForeColor = TextDark,
                Location = new Point(0, 8),
                AutoSize = true,
                BackColor = Color.Transparent,
                Visible = false
            };
            _dimensionsOptions.Controls.Add(_dimensionLabel);

            _dimensionLabel2 = new SmoothLabel
            {
                Text = "x",
                Font = new Font("Segoe UI", 10),
                ForeColor = TextDark,
                Location = new Point(88, 8),
                AutoSize = true,
                BackColor = Color.Transparent,
                Visible = false
            };
            _dimensionsOptions.Controls.Add(_dimensionLabel2);

            UpdateDimensionOptions();
        }

        private void DimensionsCombo_Changed(object? sender, EventArgs e)
        {
            UpdateDimensionOptions();
        }

        private void UpdateDimensionOptions()
        {
            // Hide all inputs
            _percentageInput.Visible = false;
            _maxWidthInput.Visible = false;
            _maxHeightInput.Visible = false;
            _fixedWidthInput.Visible = false;
            _fixedHeightInput.Visible = false;
            if (_dimensionLabel != null) _dimensionLabel.Visible = false;
            if (_dimensionLabel2 != null) _dimensionLabel2.Visible = false;

            var mode = _dimensionsCombo?.SelectedIndex ?? 0;

            switch (mode)
            {
                case 1: // Percentage
                    _percentageInput.Visible = true;
                    if (_dimensionLabel != null)
                    {
                        _dimensionLabel.Text = "%";
                        _dimensionLabel.Location = new Point(75, 8);
                        _dimensionLabel.Visible = true;
                    }
                    break;

                case 2: // Max width
                    if (_dimensionLabel != null)
                    {
                        _dimensionLabel.Text = "Max Width";
                        _dimensionLabel.Location = new Point(0, 8);
                        _dimensionLabel.Visible = true;
                    }
                    _maxWidthInput.Visible = true;
                    break;

                case 3: // Max height
                    if (_dimensionLabel != null)
                    {
                        _dimensionLabel.Text = "Max Height";
                        _dimensionLabel.Location = new Point(0, 8);
                        _dimensionLabel.Visible = true;
                    }
                    _maxHeightInput.Visible = true;
                    break;

                case 4: // Fixed
                    _fixedWidthInput.Visible = true;
                    if (_dimensionLabel2 != null) _dimensionLabel2.Visible = true;
                    _fixedHeightInput.Visible = true;
                    break;

                default: // Keep original - no resize
                    if (_dimensionLabel != null)
                    {
                        _dimensionLabel.Text = "Images keep original size";
                        _dimensionLabel.Location = new Point(0, 8);
                        _dimensionLabel.Font = new Font("Segoe UI", 9, FontStyle.Italic);
                        _dimensionLabel.ForeColor = TextMuted;
                        _dimensionLabel.Visible = true;
                    }
                    break;
            }
        }

        private void LoadSettings()
        {
            _loadingPreset = true;

            _qualitySlider.Value = _settings.Quality;

            _dimensionsCombo.SelectedIndex = _settings.ResizeMode switch
            {
                "percentage" => 1,
                "max_width" => 2,
                "max_height" => 3,
                "fixed" => 4,
                _ => 0
            };

            _percentageInput.Value = _settings.ResizePercentage;
            _maxWidthInput.Value = _settings.MaxWidth;
            _maxHeightInput.Value = _settings.MaxHeight;
            _fixedWidthInput.Value = _settings.FixedWidth;
            _fixedHeightInput.Value = _settings.FixedHeight;
            _aspectRatioToggle.Checked = _settings.KeepAspectRatio;

            UpdateDimensionOptions();
            _loadingPreset = false;
        }

        private void SaveSettings()
        {
            _settings.Quality = _qualitySlider.Value;
            _settings.ResizeMode = GetResizeMode();
            _settings.ResizePercentage = _percentageInput.Value;
            _settings.MaxWidth = _maxWidthInput.Value;
            _settings.MaxHeight = _maxHeightInput.Value;
            _settings.FixedWidth = _fixedWidthInput.Value;
            _settings.FixedHeight = _fixedHeightInput.Value;
            _settings.KeepAspectRatio = _aspectRatioToggle.Checked;
            _settings.WindowWidth = Width;
            _settings.WindowHeight = Height;
            _settings.WindowX = Location.X;
            _settings.WindowY = Location.Y;
            _settings.Save();
        }

        private string GetResizeMode()
        {
            return _dimensionsCombo.SelectedIndex switch
            {
                1 => "percentage",
                2 => "max_width",
                3 => "max_height",
                4 => "fixed",
                _ => "none"
            };
        }

        private void BrowseFiles()
        {
            using var dialog = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "Image Files|*.png;*.jpg;*.jpeg;*.gif;*.bmp;*.tiff;*.tif|All Files|*.*"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                AddFiles(dialog.FileNames);
            }
        }

        private void AddFiles(IEnumerable<string> files)
        {
            foreach (var file in files)
            {
                if (ImageConverter.IsSupported(file) && !_files.Contains(file))
                {
                    _files.Add(file);
                }
            }
            UpdateFileList();
        }

        private void UpdateFileList()
        {
            _fileList.Items.Clear();
            foreach (var file in _files)
            {
                try
                {
                    var info = new FileInfo(file);
                    var item = new ListViewItem(info.Name);
                    item.SubItems.Add(FileSizeHelper.FormatSize(info.Length));

                    if (_results.TryGetValue(file, out var result) && result.Success)
                    {
                        item.SubItems.Add(FileSizeHelper.FormatSize(result.ConvertedSize));
                        item.SubItems.Add("Saved");
                    }
                    else if (_results.TryGetValue(file, out var failedResult) && !failedResult.Success)
                    {
                        item.SubItems.Add("-");
                        item.SubItems.Add("Failed");
                    }
                    else
                    {
                        item.SubItems.Add("-");
                        item.SubItems.Add("Pending");
                    }

                    item.Tag = file;
                    _fileList.Items.Add(item);
                }
                catch { }
            }
            _statusLabel.Text = $"{_files.Count} file(s) ready";
        }

        private void RemoveSelectedFiles()
        {
            foreach (ListViewItem item in _fileList.SelectedItems)
            {
                var file = item.Tag?.ToString() ?? "";
                _files.Remove(file);
                _results.Remove(file);
            }
            UpdateFileList();
        }

        private void DropZone_DragDrop(object? sender, DragEventArgs e)
        {
            var files = e.Data?.GetData(DataFormats.FileDrop) as string[];
            if (files != null) AddFiles(files);
        }

        private async void ConvertBtn_Click(object? sender, EventArgs e)
        {
            if (_files.Count == 0)
            {
                MessageBox.Show("Please add some images to convert.", "No Files", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _convertBtn.Enabled = false;
            _convertBtn.Text = "Converting...";

            _converter.Quality = _qualitySlider.Value;
            _converter.Lossless = _settings.Lossless;
            _converter.ResizeMode = GetResizeMode();
            _converter.ResizePercentage = _percentageInput.Value;
            _converter.MaxWidth = _maxWidthInput.Value;
            _converter.MaxHeight = _maxHeightInput.Value;
            _converter.FixedWidth = _fixedWidthInput.Value;
            _converter.FixedHeight = _fixedHeightInput.Value;
            _converter.KeepAspectRatio = _aspectRatioToggle.Checked;
            _converter.OutputMode = _settings.OutputMode;
            _converter.CustomOutputFolder = _settings.CustomOutputFolder;

            // Skip files that were already successfully converted
            var filesToProcess = _files
                .Where(f => !_results.TryGetValue(f, out var r) || !r.Success)
                .ToList();

            if (filesToProcess.Count == 0)
            {
                _convertBtn.Enabled = true;
                _convertBtn.Text = "CONVERT TO WEBP";
                _statusLabel.Text = "All files already converted";
                return;
            }

            int success = 0, failed = 0;
            long totalSaved = 0;
            int total = filesToProcess.Count;
            int current = 0;
            var localResults = new Dictionary<string, ConversionResult>();
            string? lastError = null;

            await Task.Run(() =>
            {
                foreach (var file in filesToProcess)
                {
                    current++;
                    Invoke(() => _statusLabel.Text = $"Converting {current}/{total}...");

                    try
                    {
                        if (_converter.ConvertToWebP(file, out var result))
                        {
                            success++;
                            totalSaved += result.SizeSaved;
                            localResults[file] = result;
                        }
                        else
                        {
                            failed++;
                            localResults[file] = result;
                            lastError = result.ErrorMessage;
                        }
                    }
                    catch (Exception ex)
                    {
                        failed++;
                        localResults[file] = new ConversionResult
                        {
                            InputPath = file,
                            Success = false,
                            ErrorMessage = ex.Message
                        };
                        lastError = ex.Message;
                    }
                }
            });

            // Copy results to main dictionary on UI thread
            foreach (var kvp in localResults)
            {
                _results[kvp.Key] = kvp.Value;
            }

            _convertBtn.Enabled = true;
            _convertBtn.Text = "CONVERT TO WEBP";

            UpdateFileList();
            _fileList.Refresh();

            int skipped = _files.Count - filesToProcess.Count;
            var savedStr = totalSaved > 0 ? $" (saved {FileSizeHelper.FormatSize(totalSaved)})" : "";
            var skippedStr = skipped > 0 ? $", {skipped} skipped" : "";
            _statusLabel.Text = $"Done: {success} converted, {failed} failed{skippedStr}{savedStr}";

            if (failed > 0 && lastError != null)
                _statusLabel.Text += $" — Last error: {lastError}";
        }

        private void SettingsBtn_Click(object? sender, EventArgs e)
        {
            using var settingsForm = new SettingsForm(_settings, _presetManager);
            if (settingsForm.ShowDialog(this) == DialogResult.OK)
            {
                // Settings are saved in the form
            }
        }

        private async void CheckUpdateLink_Click(object? sender, EventArgs e)
        {
            if (sender is LinkLabel link)
            {
                link.Enabled = false;
                link.Text = "Checking...";
            }

            try
            {
                var updateInfo = await UpdateChecker.CheckForUpdatesAsync();

                if (updateInfo == null)
                {
                    MessageBox.Show(
                        "Could not check for updates.\nPlease check your internet connection.",
                        "Update Check Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (UpdateChecker.IsNewerVersion(updateInfo.Version))
                {
                    var result = MessageBox.Show(
                        $"A new version is available!\n\n" +
                        $"Current version: {UpdateChecker.CurrentVersion}\n" +
                        $"New version: {updateInfo.Version}\n\n" +
                        $"{updateInfo.ReleaseNotes}\n\n" +
                        "Would you like to download and install the update?",
                        "Update Available",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Information);

                    if (result == DialogResult.Yes)
                    {
                        if (!string.IsNullOrEmpty(updateInfo.DownloadUrl))
                        {
                            // Show download progress
                            using var progressForm = new Form
                            {
                                Text = "Downloading Update",
                                Size = new Size(400, 120),
                                StartPosition = FormStartPosition.CenterParent,
                                FormBorderStyle = FormBorderStyle.FixedDialog,
                                MaximizeBox = false,
                                MinimizeBox = false,
                                BackColor = Color.White
                            };

                            var progressBar = new ProgressBar
                            {
                                Location = new Point(20, 30),
                                Size = new Size(340, 25),
                                Style = ProgressBarStyle.Continuous
                            };

                            var progressLabel = new Label
                            {
                                Text = "Downloading update...",
                                Location = new Point(20, 60),
                                AutoSize = true
                            };

                            progressForm.Controls.Add(progressBar);
                            progressForm.Controls.Add(progressLabel);
                            progressForm.Show(this);

                            var progress = new Progress<int>(p =>
                            {
                                progressBar.Value = p;
                                progressLabel.Text = $"Downloading... {p}%";
                            });

                            bool success = await UpdateChecker.DownloadAndInstallUpdateAsync(updateInfo.DownloadUrl, progress);

                            progressForm.Close();

                            if (success)
                            {
                                MessageBox.Show(
                                    "Update downloaded. The installer will now launch.\nThe application will close.",
                                    "Update Ready",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                                Application.Exit();
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Failed to download update.\nPlease try again or download manually.",
                                    "Download Failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                                UpdateChecker.OpenReleasesPage();
                            }
                        }
                        else
                        {
                            UpdateChecker.OpenReleasesPage();
                        }
                    }
                }
                else
                {
                    MessageBox.Show(
                        $"You are using the latest version ({UpdateChecker.CurrentVersion}).",
                        "No Updates",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            finally
            {
                if (sender is LinkLabel link2)
                {
                    link2.Enabled = true;
                    link2.Text = "Check for updates";
                }
            }
        }

        private async void MainForm_Shown(object? sender, EventArgs e)
        {
            try
            {
                var update = await UpdateChecker.CheckForUpdatesQuietlyAsync();
                if (update != null)
                {
                    var label = _updateBanner.Controls["bannerLabel"] as Label;
                    var download = _updateBanner.Controls["bannerDownload"] as LinkLabel;
                    if (label != null)
                        label.Text = $"Winwebp v{update.Version} is available!";
                    if (download != null)
                        download.Location = new Point(label!.Right + 12, download.Location.Y);
                    _updateBanner.Visible = true;
                }
            }
            catch
            {
                // Silent — don't disturb the user on failure
            }
        }

        public void ReceiveFiles(IEnumerable<string> filePaths)
        {
            if (InvokeRequired)
            {
                Invoke(() => ReceiveFiles(filePaths));
                return;
            }

            AddFiles(filePaths);

            // Bring window to foreground
            if (WindowState == FormWindowState.Minimized)
                WindowState = FormWindowState.Normal;
            Activate();
        }
    }
}
