\
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PdmFolderCreator;

public sealed class MainForm : Form
{
    private const string VaultName = "WAT_PDM_PRD";

    private readonly TextBox _partFile = new();
    private readonly Button _browse = new();
    private readonly Button _create = new();
    private readonly Button _clear = new();
    private readonly Label _status = new();
    private readonly ProgressBar _progress = new();
    private readonly Label _progressText = new();
    private readonly Label _created = new();
    private readonly Label _skipped = new();
    private readonly Label _failed = new();
    private readonly Label _invalid = new();
    private readonly Label _current = new();
    private readonly TextBox _log = new();

    private volatile bool _busy;

    public MainForm()
    {
        Text = "PDM Folder Creator";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1100, 760);
        BackColor = Color.FromArgb(235, 244, 255);
        Font = new Font("Segoe UI", 9F);
        Icon = LoadIconFallback();

        BuildUi();
        ApplyTheme();

        _partFile.Text = @"C:\WAT_PDM_PRD\...\partnumbers.txt";
        SetStatus("Ready.");
        AppendLog("Ready.");
    }

    private static Icon LoadIconFallback()
    {
        try
        {
            var p = Path.Combine(AppContext.BaseDirectory, "app.ico");
            return File.Exists(p) ? new Icon(p) : SystemIcons.Application;
        }
        catch
        {
            return SystemIcons.Application;
        }
    }

    private void BuildUi()
    {
        var top = new Panel
        {
            Dock = DockStyle.Top,
            Height = 205,
            Padding = new Padding(18),
            BackColor = Color.White
        };

        var statusPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 128,
            Padding = new Padding(18, 8, 18, 8),
            BackColor = Color.FromArgb(248, 251, 255)
        };

        var logPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18, 8, 18, 18),
            BackColor = Color.FromArgb(15, 23, 32)
        };

        var title = new Label
        {
            AutoSize = true,
            Text = "PDM Folder Creator",
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 76, 129),
            Location = new Point(18, 14)
        };

        var subtitle = new Label
        {
            AutoSize = false,
            Text = "Choose a partnumbers.txt file anywhere in your PDM vault. The app will create one top-level folder per part number.",
            Font = new Font("Segoe UI", 10F),
            ForeColor = Color.FromArgb(80, 100, 120),
            Location = new Point(21, 58),
            Size = new Size(1000, 28)
        };

        _partFile.Location = new Point(25, 100);
        _partFile.Size = new Size(700, 30);
        _partFile.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _partFile.Font = new Font("Segoe UI", 10F);

        _browse.Text = "Browse";
        _browse.Location = new Point(740, 98);
        _browse.Size = new Size(118, 36);
        _browse.Click += (_, _) => Browse();

        _create.Text = "Create Folders";
        _create.Location = new Point(868, 98);
        _create.Size = new Size(140, 36);
        _create.Click += async (_, _) => await CreateFoldersAsync();

        _clear.Text = "Clear Log";
        _clear.Location = new Point(1018, 98);
        _clear.Size = new Size(92, 36);
        _clear.Click += (_, _) =>
        {
            _log.Clear();
            AppendLog("Log cleared.");
        };

        var example = new Label
        {
            AutoSize = true,
            Text = @"Example path: C:\WAT_PDM_PRD\...\partnumbers.txt",
            Location = new Point(25, 146),
            ForeColor = Color.FromArgb(80, 100, 120)
        };

        top.Controls.AddRange([title, subtitle, _partFile, _browse, _create, _clear, example]);

        _status.Location = new Point(24, 18);
        _status.AutoSize = true;
        _status.Font = new Font("Segoe UI", 10F);

        _progress.Location = new Point(28, 46);
        _progress.Size = new Size(1050, 20);
        _progress.Style = ProgressBarStyle.Continuous;

        _progressText.Location = new Point(24, 76);
        _progressText.AutoSize = true;

        var createdTitle = StatTitle("Created:", new Point(100, 76));
        _created.Location = new Point(155, 76);
        _created.AutoSize = true;

        var skippedTitle = StatTitle("Skipped:", new Point(220, 76));
        _skipped.Location = new Point(276, 76);
        _skipped.AutoSize = true;

        var failedTitle = StatTitle("Failed:", new Point(340, 76));
        _failed.Location = new Point(391, 76);
        _failed.AutoSize = true;

        var invalidTitle = StatTitle("Invalid:", new Point(455, 76));
        _invalid.Location = new Point(508, 76);
        _invalid.AutoSize = true;

        var currentTitle = StatTitle("Current:", new Point(24, 100));
        _current.Location = new Point(82, 100);
        _current.AutoSize = true;

        statusPanel.Controls.AddRange([
            _status, _progress, _progressText,
            createdTitle, _created,
            skippedTitle, _skipped,
            failedTitle, _failed,
            invalidTitle, _invalid,
            currentTitle, _current
        ]);

        _log.Dock = DockStyle.Fill;
        _log.Multiline = true;
        _log.ReadOnly = true;
        _log.ScrollBars = ScrollBars.Vertical;
        _log.Font = new Font("Consolas", 9F);
        _log.BackColor = Color.FromArgb(15, 23, 32);
        _log.ForeColor = Color.FromArgb(215, 236, 255);

        logPanel.Controls.Add(_log);

        Controls.Add(logPanel);
        Controls.Add(statusPanel);
        Controls.Add(top);
    }

    private static Label StatTitle(string text, Point loc) => new()
    {
        AutoSize = true,
        Text = text,
        Location = loc,
        Font = new Font("Segoe UI", 9F, FontStyle.Bold),
        ForeColor = Color.FromArgb(74, 100, 122)
    };

    private void ApplyTheme()
    {
        _browse.BackColor = Color.FromArgb(236, 246, 255);
        _browse.ForeColor = Color.FromArgb(15, 76, 129);
        _browse.FlatStyle = FlatStyle.Flat;
        _browse.FlatAppearance.BorderColor = Color.FromArgb(165, 201, 233);

        _create.BackColor = Color.FromArgb(47, 127, 215);
        _create.ForeColor = Color.White;
        _create.FlatStyle = FlatStyle.Flat;
        _create.FlatAppearance.BorderSize = 0;

        _clear.BackColor = Color.FromArgb(255, 235, 235);
        _clear.ForeColor = Color.FromArgb(160, 28, 28);
        _clear.FlatStyle = FlatStyle.Flat;
        _clear.FlatAppearance.BorderColor = Color.FromArgb(242, 180, 180);
    }

    private void Browse()
    {
        using var ofd = new OpenFileDialog
        {
            Title = "Select partnumbers.txt",
            Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
            CheckFileExists = true,
            CheckPathExists = true
        };

        if (File.Exists(_partFile.Text))
        {
            try { ofd.InitialDirectory = Path.GetDirectoryName(_partFile.Text); }
            catch { /* ignore */ }
        }

        if (ofd.ShowDialog(this) == DialogResult.OK)
        {
            _partFile.Text = ofd.FileName;
            SetStatus("File selected.");
        }
    }

    private async Task CreateFoldersAsync()
    {
        if (_busy) return;
        _busy = true;
        SetUiEnabled(false);

        try
        {
            await Task.Run(() => CreateFolders());
        }
        finally
        {
            _busy = false;
            SetUiEnabled(true);
        }
    }

    private void SetUiEnabled(bool enabled)
    {
        _partFile.Enabled = enabled;
        _browse.Enabled = enabled;
        _create.Enabled = enabled;
        _clear.Enabled = enabled;
        UseWaitCursor = !enabled;
    }

    private void CreateFolders()
    {
        var input = _partFile.Text.Trim();
        if (string.IsNullOrWhiteSpace(input))
        {
            ShowError("Choose partnumbers.txt first.");
            return;
        }

        if (!File.Exists(input))
        {
            ShowError("File not found:\n\n" + input);
            return;
        }

        var destination = Path.GetDirectoryName(input) ?? string.Empty;
        var logPath = Path.Combine(AppContext.BaseDirectory, "PdmFolderCreator.log");

        var validParts = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var invalidCount = 0;
        var duplicateInputCount = 0;

        foreach (var raw in File.ReadAllLines(input))
        {
            var part = raw.Trim().Trim('\uFEFF');
            if (string.IsNullOrWhiteSpace(part) || part.StartsWith("#", StringComparison.Ordinal))
                continue;

            if (!IsValidFolderName(part))
            {
                invalidCount++;
                continue;
            }

            if (!seen.Add(part))
            {
                duplicateInputCount++;
                continue;
            }

            validParts.Add(part);
        }

        if (validParts.Count == 0)
        {
            Invoke(() =>
            {
                SetStatus("No valid part numbers found.");
                MessageBox.Show(this, "No valid part numbers found in the text file.", "PDM Folder Creator", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            });
            return;
        }

        Invoke(() =>
        {
            _progress.Value = 0;
            _progressText.Text = "0%";
            _created.Text = "0";
            _skipped.Text = "0";
            _failed.Text = "0";
            _invalid.Text = invalidCount.ToString();
            _current.Text = "Connecting...";
            SetStatus("Connecting to PDM...");
            AppendLog($"Input: {input}");
            AppendLog($"Destination: {destination}");
            AppendLog($"Vault: {VaultName}");
            AppendLog(new string('-', 70));
        });

        int created = 0, skipped = 0, failed = 0;

        dynamic? vault = null;
        dynamic? parentFolder = null;
        try
        {
            vault = Activator.CreateInstance(Type.GetTypeFromProgID("ConisioLib.EdmVault")
                    ?? throw new InvalidOperationException("SOLIDWORKS PDM is not installed or the COM object is unavailable."));

            vault.LoginAuto(VaultName, 0);
            parentFolder = vault.GetFolderFromPath(destination);
            if (parentFolder is null)
                throw new InvalidOperationException("Destination folder was not found in PDM: " + destination);

            for (int i = 0; i < validParts.Count; i++)
            {
                var pn = validParts[i];
                var pct = (int)Math.Round(((i + 1) * 100.0) / validParts.Count);

                Invoke(() =>
                {
                    _current.Text = "Creating: " + pn;
                    _progress.Value = pct;
                    _progressText.Text = pct + "%";
                    SetStatus("Creating " + pn + "...");
                });

                try
                {
                    bool exists = false;
                    try
                    {
                        var existing = parentFolder.GetSubFolder(pn);
                        exists = existing != null;
                    }
                    catch
                    {
                        exists = false;
                    }

                    if (exists)
                    {
                        skipped++;
                        Invoke(() =>
                        {
                            _skipped.Text = skipped.ToString();
                            AppendLog("SKIPPED (already exists): " + pn);
                        });
                        continue;
                    }

                    var createdFolder = parentFolder.CreateFolderPath(pn, 0);
                    if (createdFolder is null)
                        throw new InvalidOperationException("Folder creation returned no result.");

                    created++;
                    Invoke(() =>
                    {
                        _created.Text = created.ToString();
                        AppendLog("CREATED: " + pn);
                    });
                }
                catch (Exception ex)
                {
                    failed++;
                    Invoke(() =>
                    {
                        _failed.Text = failed.ToString();
                        AppendLog("FAILED: " + pn + " | " + ex.Message);
                    });
                }
            }

            File.WriteAllText(logPath,
                "PDM Folder Creator\r\n" +
                $"Run: {DateTime.Now}\r\n" +
                $"Vault: {VaultName}\r\n" +
                $"Destination: {destination}\r\n" +
                $"Input: {input}\r\n" +
                new string('-', 70) + "\r\n" +
                $"Created: {created}\r\n" +
                $"Skipped: {skipped}\r\n" +
                $"Invalid names: {invalidCount}\r\n" +
                $"Duplicate input lines: {duplicateInputCount}\r\n" +
                $"Failed: {failed}\r\n");
        }
        catch (Exception ex)
        {
            Invoke(() =>
            {
                SetStatus("Failed.");
                _current.Text = "Failed.";
                AppendLog("FATAL: " + ex.Message);
                MessageBox.Show(this, ex.ToString(), "PDM Folder Creator", MessageBoxButtons.OK, MessageBoxIcon.Error);
            });
            return;
        }
        finally
        {
            try
            {
                if (vault is not null)
                {
                    // no-op; COM cleanup is handled by runtime
                }
            }
            catch { /* ignore */ }
        }

        Invoke(() =>
        {
            _progress.Value = 100;
            _progressText.Text = "100%";
            _current.Text = "Completed.";
            SetStatus("Completed.");
            MessageBox.Show(this,
                "Finished.\n\n" +
                $"Created: {created}\n" +
                $"Skipped: {skipped}\n" +
                $"Invalid names: {invalidCount}\n" +
                $"Duplicate input lines: {duplicateInputCount}\n" +
                $"Failed: {failed}\n\n" +
                $"Log file:\n{logPath}",
                "PDM Folder Creator",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        });
    }

    private static bool IsValidFolderName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name is "." or "..")
            return false;

        if (name.EndsWith('.') || name.EndsWith(' '))
            return false;

        if (name.Length > 240)
            return false;

        foreach (var c in Path.GetInvalidFileNameChars())
        {
            if (name.IndexOf(c) >= 0)
                return false;
        }

        foreach (var ch in name)
        {
            if (ch < 32)
                return false;
        }

        return true;
    }

    private void SetStatus(string text) => _status.Text = text;

    private void AppendLog(string text)
    {
        if (_log.InvokeRequired)
        {
            _log.BeginInvoke(new Action(() => AppendLog(text)));
            return;
        }

        _log.AppendText(text + Environment.NewLine);
        _log.SelectionStart = _log.TextLength;
        _log.ScrollToCaret();
    }

    private void ShowError(string message)
    {
        SetStatus(message);
        MessageBox.Show(this, message, "PDM Folder Creator", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
