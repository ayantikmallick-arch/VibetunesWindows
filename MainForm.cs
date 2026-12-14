using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace VibeTunesWindows
{
    public class MainForm : Form
    {
        private readonly WebView2 _webView;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        public MainForm()
        {
            Text = "VibeTunes — Desktop Music Player";
            Size = new Size(1240, 820);
            MinimumSize = new Size(420, 640);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(9, 10, 13);

            // Enable Windows 11/10 dark title bar
            try
            {
                int dark = 1;
                DwmSetWindowAttribute(Handle, 20, ref dark, sizeof(int));
            }
            catch { }

            _webView = new WebView2
            {
                Dock = DockStyle.Fill,
                DefaultBackgroundColor = Color.FromArgb(9, 10, 13)
            };
            Controls.Add(_webView);
            Load += MainForm_Load;
        }

        private async void MainForm_Load(object? sender, EventArgs e)
        {
            try
            {
                string userDataDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "VibeTunesWindows",
                    "WebView2Data"
                );
                var env = await CoreWebView2Environment.CreateAsync(null, userDataDir);
                await _webView.EnsureCoreWebView2Async(env);

                _webView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
                _webView.CoreWebView2.Settings.IsStatusBarEnabled = false;
                _webView.CoreWebView2.Settings.AreDevToolsEnabled = false;

                await _webView.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(
                    "window.VT_WINDOWS_APP = true; window.VT_PLATFORM = 'windows';"
                );

                string wwwDir = Path.Combine(AppContext.BaseDirectory, "www");
                if (Directory.Exists(wwwDir))
                {
                    _webView.CoreWebView2.SetVirtualHostNameToFolderMapping(
                        "app.vibetunes.local",
                        wwwDir,
                        CoreWebView2HostResourceAccessKind.Allow
                    );
                    _webView.CoreWebView2.Navigate("https://app.vibetunes.local/index.html");
                }
                else
                {
                    _webView.CoreWebView2.Navigate("https://vibetunes-six.vercel.app/app");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to initialize VibeTunes WebView2 runtime:\n" + ex.Message,
                    "VibeTunes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
