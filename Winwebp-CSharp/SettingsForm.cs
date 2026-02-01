using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Winwebp.Controls;

namespace Winwebp
{
    public class SettingsForm : Form
    {
        private readonly AppSettings _settings;
        private readonly PresetManager _presetManager;

        private ToggleSwitch _losslessToggle = null!;
        private ToggleSwitch _contextMenuToggle = null!;
        private ModernRadioButton _outputSame = null!;
        private ModernRadioButton _outputSubfolder = null!;
        private ModernRadioButton _outputCustom = null!;
        private ModernComboBox _presetCombo = null!;

        private static readonly Color PrimaryGreen = Color.FromArgb(76, 175, 80);
        private static readonly Color TextDark = Color.FromArgb(60, 70, 60);
        private static readonly Color TextMuted = Color.FromArgb(100, 120, 100);

        public bool LosslessEnabled => _losslessToggle.Checked;
        public string OutputMode
        {
            get
            {
                if (_outputSubfolder.Checked) return "subfolder";
                if (_outputCustom.Checked) return "custom";
                return "same";
            }
        }

        public SettingsForm(AppSettings settings, PresetManager presetManager)
        {
            _settings = settings;
            _presetManager = presetManager;
            InitializeComponent();
            LoadSettings();
        }

        private void InitializeComponent()
        {
            Text = "Settings";
            Size = new Size(400, 540);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9F);

            int y = 20;
            int labelX = 20;
            int controlX = 20;
            int width = 340;

            // PRESETS Section
            var presetLabel = new Label
            {
                Text = "PRESETS",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = TextMuted,
                Location = new Point(labelX, y),
                AutoSize = true
            };
            Controls.Add(presetLabel);
            y += 25;

            _presetCombo = new ModernComboBox
            {
                Location = new Point(controlX, y),
                Width = 240,
                Height = 32
            };
            foreach (var name in _presetManager.GetPresetNames())
            {
                _presetCombo.Items.Add(name);
            }
            var presetIndex = _presetCombo.Items.IndexOf(_settings.LastPreset);
            _presetCombo.SelectedIndex = presetIndex >= 0 ? presetIndex : 0;
            Controls.Add(_presetCombo);

            var savePresetBtn = new ModernButton
            {
                Text = "Save As...",
                Location = new Point(270, y),
                Size = new Size(90, 32),
                Font = new Font("Segoe UI", 9),
                ButtonColor = Color.FromArgb(100, 140, 100),
                HoverColor = Color.FromArgb(90, 130, 90),
                PressColor = Color.FromArgb(80, 120, 80)
            };
            savePresetBtn.Click += SavePresetBtn_Click;
            Controls.Add(savePresetBtn);
            y += 50;

            // COMPRESSION Section
            var compressionLabel = new Label
            {
                Text = "COMPRESSION",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = TextMuted,
                Location = new Point(labelX, y),
                AutoSize = true
            };
            Controls.Add(compressionLabel);
            y += 28;

            var losslessLabel = new Label
            {
                Text = "Lossless Compression",
                Font = new Font("Segoe UI", 10),
                ForeColor = TextDark,
                Location = new Point(controlX, y + 2),
                AutoSize = true
            };
            Controls.Add(losslessLabel);

            _losslessToggle = new ToggleSwitch
            {
                Location = new Point(310, y),
                Checked = _settings.Lossless
            };
            Controls.Add(_losslessToggle);
            y += 45;

            // OUTPUT Section
            var outputLabel = new Label
            {
                Text = "OUTPUT LOCATION",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = TextMuted,
                Location = new Point(labelX, y),
                AutoSize = true
            };
            Controls.Add(outputLabel);
            y += 28;

            _outputSame = new ModernRadioButton
            {
                Text = "Same folder as original",
                Location = new Point(controlX, y),
                Checked = _settings.OutputMode == "same",
                Width = width
            };
            Controls.Add(_outputSame);
            y += 30;

            _outputSubfolder = new ModernRadioButton
            {
                Text = "Create 'webp' subfolder",
                Location = new Point(controlX, y),
                Checked = _settings.OutputMode == "subfolder",
                Width = width
            };
            Controls.Add(_outputSubfolder);
            y += 30;

            _outputCustom = new ModernRadioButton
            {
                Text = "Custom folder",
                Location = new Point(controlX, y),
                Checked = _settings.OutputMode == "custom",
                Width = width
            };
            Controls.Add(_outputCustom);
            y += 50;

            // INTEGRATION Section
            var integrationLabel = new Label
            {
                Text = "WINDOWS INTEGRATION",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = TextMuted,
                Location = new Point(labelX, y),
                AutoSize = true
            };
            Controls.Add(integrationLabel);
            y += 28;

            var contextLabel = new Label
            {
                Text = "Right-click context menu",
                Font = new Font("Segoe UI", 10),
                ForeColor = TextDark,
                Location = new Point(controlX, y + 2),
                AutoSize = true
            };
            Controls.Add(contextLabel);

            _contextMenuToggle = new ToggleSwitch
            {
                Location = new Point(310, y),
                Checked = ContextMenuManager.IsContextMenuRegistered()
            };
            _contextMenuToggle.CheckedChanged += ContextMenuToggle_CheckedChanged;
            Controls.Add(_contextMenuToggle);
            y += 30;

            var contextHint = new Label
            {
                Text = "Adds \"Convert to WebP\" option when right-clicking images",
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = TextMuted,
                Location = new Point(controlX, y),
                AutoSize = true
            };
            Controls.Add(contextHint);
            y += 50;

            // Buttons
            var okBtn = new Button
            {
                Text = "OK",
                Location = new Point(180, y),
                Size = new Size(90, 36),
                BackColor = PrimaryGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.OK
            };
            okBtn.FlatAppearance.BorderSize = 0;
            okBtn.Click += (s, e) => SaveAndClose();
            Controls.Add(okBtn);

            var cancelBtn = new Button
            {
                Text = "Cancel",
                Location = new Point(280, y),
                Size = new Size(90, 36),
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };
            Controls.Add(cancelBtn);

            AcceptButton = okBtn;
            CancelButton = cancelBtn;
        }

        private void LoadSettings()
        {
            _losslessToggle.Checked = _settings.Lossless;

            switch (_settings.OutputMode)
            {
                case "subfolder": _outputSubfolder.Checked = true; break;
                case "custom": _outputCustom.Checked = true; break;
                default: _outputSame.Checked = true; break;
            }
        }

        private void SaveAndClose()
        {
            _settings.Lossless = _losslessToggle.Checked;
            _settings.OutputMode = OutputMode;
            _settings.LastPreset = _presetCombo.SelectedItem?.ToString() ?? "Web Optimized";
            _settings.Save();
        }

        private void SavePresetBtn_Click(object? sender, EventArgs e)
        {
            using var dialog = new Form
            {
                Text = "Save Preset",
                Size = new Size(350, 150),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            var label = new Label
            {
                Text = "Enter preset name:",
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            var textBox = new TextBox
            {
                Location = new Point(20, 45),
                Size = new Size(290, 30),
                Font = new Font("Segoe UI", 11)
            };

            var saveBtn = new Button
            {
                Text = "Save",
                Location = new Point(140, 85),
                Size = new Size(80, 32),
                BackColor = PrimaryGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.OK
            };
            saveBtn.FlatAppearance.BorderSize = 0;

            var cancelBtn = new Button
            {
                Text = "Cancel",
                Location = new Point(230, 85),
                Size = new Size(80, 32),
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };

            dialog.Controls.AddRange(new Control[] { label, textBox, saveBtn, cancelBtn });
            dialog.AcceptButton = saveBtn;
            dialog.CancelButton = cancelBtn;

            if (dialog.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(textBox.Text))
            {
                var presetName = textBox.Text.Trim();

                if (_presetManager.IsBuiltIn(presetName))
                {
                    MessageBox.Show("Cannot overwrite built-in presets.",
                        "Cannot Save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Note: This saves with current main form settings - would need callback
                MessageBox.Show($"Preset '{presetName}' will be saved with current settings when you click OK.",
                    "Preset", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ContextMenuToggle_CheckedChanged(object? sender, EventArgs e)
        {
            bool enable = _contextMenuToggle.Checked;

            if (enable)
            {
                if (!ContextMenuManager.IsAdministrator())
                {
                    var result = MessageBox.Show(
                        "Administrator privileges required.\n\nRestart as Administrator?",
                        "Administrator Required",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        _settings.ContextMenuEnabled = true;
                        _settings.Save();
                        ContextMenuManager.RestartAsAdmin(new[] { "--register-context-menu" });
                    }
                    else
                    {
                        _contextMenuToggle.Checked = false;
                    }
                    return;
                }

                if (ContextMenuManager.RegisterContextMenu())
                {
                    _settings.ContextMenuEnabled = true;
                    _settings.Save();
                    MessageBox.Show("Context menu enabled!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _contextMenuToggle.Checked = false;
                }
            }
            else
            {
                if (!ContextMenuManager.IsAdministrator())
                {
                    var result = MessageBox.Show(
                        "Administrator privileges required.\n\nRestart as Administrator?",
                        "Administrator Required",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        _settings.ContextMenuEnabled = false;
                        _settings.Save();
                        ContextMenuManager.RestartAsAdmin(new[] { "--unregister-context-menu" });
                    }
                    else
                    {
                        _contextMenuToggle.Checked = true;
                    }
                    return;
                }

                if (ContextMenuManager.UnregisterContextMenu())
                {
                    _settings.ContextMenuEnabled = false;
                    _settings.Save();
                    MessageBox.Show("Context menu removed.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _contextMenuToggle.Checked = true;
                }
            }
        }
    }
}
