using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace VibeTunesSetup
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            if (args.Length > 0 && args[0].Equals("--uninstall", StringComparison.OrdinalIgnoreCase))
            {
                UninstallVibeTunes();
                return;
            }
            ApplicationConfiguration.Initialize();
            Application.Run(new SetupForm());
        }

        private static void UninstallVibeTunes()
        {
            try
            {
                string defaultDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Programs", "VibeTunes"
                );
                using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\VibeTunes", false);
                string installDir = key?.GetValue("InstallLocation")?.ToString() ?? defaultDir;

                var confirm = MessageBox.Show(
                    "Uninstall VibeTunes Desktop from your computer?",
                    "VibeTunes Uninstall",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );
                if (confirm != DialogResult.Yes) return;

                foreach (var p in Process.GetProcessesByName("VibeTunes"))
                {
                    try { p.Kill(); } catch { }
                }

                string desktopLnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "VibeTunes.lnk");
                if (File.Exists(desktopLnk)) File.Delete(desktopLnk);

                string startDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "VibeTunes");
                if (Directory.Exists(startDir)) Directory.Delete(startDir, true);

                Registry.CurrentUser.DeleteSubKeyTree(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\VibeTunes", false);

                if (Directory.Exists(installDir))
                {
                    Process.Start(new ProcessStartInfo("cmd.exe", $"/c timeout /t 2 >nul & rmdir /s /q \"{installDir}\"")
                    {
                        CreateNoWindow = true,
                        UseShellExecute = false
                    });
                }
                MessageBox.Show("VibeTunes Desktop has been uninstalled.", "VibeTunes", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Uninstall error: " + ex.Message, "VibeTunes", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class SetupForm : Form
    {
        private readonly TextBox _pathBox;
        private readonly CheckBox _chkDesktop;
        private readonly CheckBox _chkStartMenu;
        private readonly CheckBox _chkLaunch;
        private readonly ProgressBar _progress;
        private readonly Label _statusLbl;
        private readonly Button _installBtn;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        public SetupForm()
        {
            Text = "VibeTunes Desktop v1.2.2 — Setup";
            Size = new Size(520, 390);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(12, 13, 18);
            ForeColor = Color.White;

            try { int dark = 1; DwmSetWindowAttribute(Handle, 20, ref dark, sizeof(int)); } catch { }

            var title = new Label
            {
                Text = "Install VibeTunes Desktop",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(24, 20),
                AutoSize = true
            };
            var sub = new Label
            {
                Text = "Fast Windows music player with Cross-Device Control, Synced Lyrics & Browser Sign-In.",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(165, 170, 185),
                Location = new Point(24, 54),
                Size = new Size(460, 36)
            };

            var dirLbl = new Label
            {
                Text = "Destination Folder:",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(24, 102),
                AutoSize = true
            };

            _pathBox = new TextBox
            {
                Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "VibeTunes"),
                Location = new Point(24, 126),
                Size = new Size(368, 26),
                BackColor = Color.FromArgb(24, 26, 34),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var browseBtn = new Button
            {
                Text = "Browse...",
                Location = new Point(400, 125),
                Size = new Size(84, 27),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(34, 37, 48),
                ForeColor = Color.White
            };
            browseBtn.Click += (s, e) =>
            {
                using var dlg = new FolderBrowserDialog { SelectedPath = _pathBox.Text };
                if (dlg.ShowDialog() == DialogResult.OK) _pathBox.Text = Path.Combine(dlg.SelectedPath, "VibeTunes");
            };

            _chkDesktop = new CheckBox
            {
                Text = "Create Desktop shortcut",
                Checked = true,
                Location = new Point(24, 168),
                AutoSize = true,
                ForeColor = Color.Gainsboro
            };
            _chkStartMenu = new CheckBox
            {
                Text = "Create Start Menu shortcut",
                Checked = true,
                Location = new Point(24, 194),
                AutoSize = true,
                ForeColor = Color.Gainsboro
            };
            _chkLaunch = new CheckBox
            {
                Text = "Launch VibeTunes after installation",
                Checked = true,
                Location = new Point(24, 220),
                AutoSize = true,
                ForeColor = Color.Gainsboro
            };

            _progress = new ProgressBar
            {
                Location = new Point(24, 258),
                Size = new Size(460, 18),
                Style = ProgressBarStyle.Continuous
            };

            _statusLbl = new Label
            {
                Text = "Ready to install VibeTunes v1.2.2",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(165, 170, 185),
                Location = new Point(24, 282),
                Size = new Size(460, 20)
            };

            _installBtn = new Button
            {
                Text = "Install",
                Location = new Point(364, 308),
                Size = new Size(120, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(30, 215, 96),
                ForeColor = Color.FromArgb(9, 10, 13),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            _installBtn.FlatAppearance.BorderSize = 0;
            _installBtn.Click += async (s, e) => await RunInstallAsync();

            Controls.AddRange(new Control[] { title, sub, dirLbl, _pathBox, browseBtn, _chkDesktop, _chkStartMenu, _chkLaunch, _progress, _statusLbl, _installBtn });
        }

        private async Task RunInstallAsync()
        {
            string targetDir = _pathBox.Text.Trim();
            if (string.IsNullOrEmpty(targetDir)) return;
            _installBtn.Enabled = false;
            _statusLbl.Text = "Closing running instances...";
            _progress.Value = 10;

            await Task.Run(() =>
            {
                foreach (var p in Process.GetProcessesByName("VibeTunes"))
                {
                    try { p.Kill(); p.WaitForExit(2000); } catch { }
                }
            });

            try
            {
                Directory.CreateDirectory(targetDir);
                _statusLbl.Text = "Extracting VibeTunes Desktop files...";
                _progress.Value = 35;

                await Task.Run(() =>
                {
                    using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("VibeTunesPayload.zip")
                        ?? throw new InvalidOperationException("Embedded installer payload missing.");
                    using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
                    archive.ExtractToDirectory(targetDir, overwriteFiles: true);

                    string selfExe = Environment.ProcessPath ?? "";
                    if (!string.IsNullOrEmpty(selfExe) && File.Exists(selfExe))
                    {
                        File.Copy(selfExe, Path.Combine(targetDir, "VibeTunesUninstaller.exe"), true);
                    }
                });

                _progress.Value = 75;
                _statusLbl.Text = "Creating shortcuts & Windows registry entry...";

                string exePath = Path.Combine(targetDir, "VibeTunes.exe");
                if (_chkDesktop.Checked)
                {
                    string desktopLnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "VibeTunes.lnk");
                    CreateShortcut(desktopLnk, exePath, targetDir);
                }
                if (_chkStartMenu.Checked)
                {
                    string startDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "VibeTunes");
                    Directory.CreateDirectory(startDir);
                    CreateShortcut(Path.Combine(startDir, "VibeTunes.lnk"), exePath, targetDir);
                }

                using (var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\VibeTunes"))
                {
                    key.SetValue("DisplayName", "VibeTunes Desktop");
                    key.SetValue("DisplayVersion", "1.2.2");
                    key.SetValue("Publisher", "VibeTunes");
                    key.SetValue("InstallLocation", targetDir);
                    key.SetValue("DisplayIcon", exePath);
                    key.SetValue("UninstallString", $"\"{Path.Combine(targetDir, "VibeTunesUninstaller.exe")}\" --uninstall");
                    key.SetValue("NoModify", 1, RegistryValueKind.DWord);
                    key.SetValue("NoRepair", 1, RegistryValueKind.DWord);
                }

                _progress.Value = 100;
                _statusLbl.Text = "Installation complete!";

                if (_chkLaunch.Checked && File.Exists(exePath))
                {
                    Process.Start(new ProcessStartInfo(exePath) { WorkingDirectory = targetDir, UseShellExecute = true });
                }
                Close();
            }
            catch (Exception ex)
            {
                _installBtn.Enabled = true;
                _statusLbl.Text = "Installation failed: " + ex.Message;
                MessageBox.Show("Installation failed:\n" + ex.Message, "VibeTunes Setup", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void CreateShortcut(string shortcutPath, string targetPath, string workingDir)
        {
            Type? shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null) return;
            dynamic? shell = Activator.CreateInstance(shellType);
            if (shell == null) return;
            dynamic shortcut = shell.CreateShortcut(shortcutPath);
            shortcut.TargetPath = targetPath;
            shortcut.WorkingDirectory = workingDir;
            shortcut.Description = "VibeTunes Desktop Music Player";
            shortcut.Save();
        }
    }
}
