using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace VibeTunesWindows
{
    public class MainForm : Form
    {
        private readonly WebView2 _webView;
        private HttpListener? _authListener;
        private int _authPort;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        public MainForm()
        {
            Text = "VibeTunes — Desktop Music Player";
            Size = new Size(1240, 820);
            MinimumSize = new Size(420, 640);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(9, 10, 13);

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
            FormClosed += (s, e) => { try { _authListener?.Stop(); } catch { } };
        }

        private int StartLocalAuthCallbackServer()
        {
            var l = new TcpListener(IPAddress.Loopback, 0);
            l.Start();
            int port = ((IPEndPoint)l.LocalEndpoint).Port;
            l.Stop();

            _authListener = new HttpListener();
            _authListener.Prefixes.Add($"http://127.0.0.1:{port}/auth-callback/");
            _authListener.Start();

            Task.Run(async () =>
            {
                while (_authListener != null && _authListener.IsListening)
                {
                    try
                    {
                        var ctx = await _authListener.GetContextAsync();
                        var qs = HttpUtility.ParseQueryString(ctx.Request.Url?.Query ?? "");
                        string uid = qs["uid"] ?? "";
                        string name = qs["name"] ?? "";
                        string email = qs["email"] ?? "";
                        string photo = qs["photo"] ?? "";

                        string html = "<!DOCTYPE html><html><head><meta charset='utf-8'><title>VibeTunes Sign In</title></head>" +
                                      "<body style='background:#090a0d;color:#fff;font-family:Segoe UI,sans-serif;display:flex;align-items:center;justify-content:center;height:100vh;margin:0;'>" +
                                      "<div style='text-align:center;background:#14161d;padding:32px;border-radius:16px;border:1px solid #262a38;'>" +
                                      "<h2 style='color:#1ed760;margin:0 0 8px;'>Signed in to VibeTunes!</h2>" +
                                      "<p style='color:#a1a1aa;margin:0;'>You can close this browser tab and return to VibeTunes Desktop.</p>" +
                                      "</div></body></html>";
                        byte[] buf = Encoding.UTF8.GetBytes(html);
                        ctx.Response.ContentType = "text/html; charset=utf-8";
                        ctx.Response.ContentLength64 = buf.Length;
                        await ctx.Response.OutputStream.WriteAsync(buf, 0, buf.Length);
                        ctx.Response.Close();

                        if (!string.IsNullOrEmpty(uid) || !string.IsNullOrEmpty(email))
                        {
                            BeginInvoke(new Action(async () =>
                            {
                                try
                                {
                                    if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
                                    Activate();
                                    BringToFront();
                                    string js = $"if(window.__onGoogleAuthDeepLink) window.__onGoogleAuthDeepLink({JsonSerializer.Serialize(uid)},{JsonSerializer.Serialize(name)},{JsonSerializer.Serialize(email)},{JsonSerializer.Serialize(photo)});";
                                    await _webView.CoreWebView2.ExecuteScriptAsync(js);
                                }
                                catch { }
                            }));
                        }
                    }
                    catch { break; }
                }
            });

            return port;
        }

        private void OpenUrlInSystemBrowser(string rawUrl)
        {
            try
            {
                string target = rawUrl;
                if ((target.Contains("/apk-google-auth") || target.Contains("/apk-phone-auth")) && !target.Contains("win_callback="))
                {
                    string cb = $"http://127.0.0.1:{_authPort}/auth-callback/";
                    target += (target.Contains("?") ? "&" : "?") + "win_callback=" + Uri.EscapeDataString(cb);
                }
                Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
            }
            catch { }
        }

        private static bool ShouldOpenInBrowser(string url)
        {
            if (string.IsNullOrEmpty(url)) return false;
            return url.Contains("/apk-google-auth", StringComparison.OrdinalIgnoreCase)
                || url.Contains("/apk-phone-auth", StringComparison.OrdinalIgnoreCase)
                || url.Contains("accounts.google.com", StringComparison.OrdinalIgnoreCase);
        }

        private async void MainForm_Load(object? sender, EventArgs e)
        {
            try
            {
                _authPort = StartLocalAuthCallbackServer();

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
                    $"window.VT_WINDOWS_APP = true; window.VT_PLATFORM = 'windows'; window.VT_WIN_AUTH_CALLBACK = 'http://127.0.0.1:{_authPort}/auth-callback/';"
                );

                _webView.CoreWebView2.NewWindowRequested += (s, args) =>
                {
                    if (ShouldOpenInBrowser(args.Uri))
                    {
                        args.Handled = true;
                        OpenUrlInSystemBrowser(args.Uri);
                    }
                };

                _webView.CoreWebView2.NavigationStarting += (s, args) =>
                {
                    if (ShouldOpenInBrowser(args.Uri))
                    {
                        args.Cancel = true;
                        OpenUrlInSystemBrowser(args.Uri);
                    }
                };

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
