using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace MicroTV;

static class Program
{
    private const string StartUrl = "https://microtv.cv";

    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }

    private static bool IsAllowedHost(string? rawUri)
    {
        if (string.IsNullOrWhiteSpace(rawUri))
            return false;

        if (!Uri.TryCreate(rawUri, UriKind.Absolute, out var uri))
            return false;

        if (uri.Scheme is not ("https" or "http"))
            return false;

        string host = uri.Host.ToLowerInvariant();
        return host == "microtv.cv"
            || host == "link.microtv.cv"
            || host == "appst.dev"
            || host == "play.appst.dev"
            || host.EndsWith(".microtv.cv")
            || host.EndsWith(".appst.dev");
    }

    private sealed class MainForm : Form
    {
        private readonly WebView2 _webView;

        public MainForm()
        {
            Text = "MicroTV";
            Size = new Size(1280, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.Black;

            _webView = new WebView2
            {
                Dock = DockStyle.Fill
            };
            Controls.Add(_webView);

            Load += async (_, _) => await InitWebViewAsync();
        }

        private async System.Threading.Tasks.Task InitWebViewAsync()
        {
            string userDataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "MicroTV",
                "WebView2Data"
            );

            var env = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
            await _webView.EnsureCoreWebView2Async(env);

            var settings = _webView.CoreWebView2.Settings;
            settings.AreDefaultContextMenusEnabled = true;
            settings.IsStatusBarEnabled = false;

            _webView.CoreWebView2.NewWindowRequested += (_, e) =>
            {
                e.Handled = true;
                if (IsAllowedHost(e.Uri))
                {
                    _webView.CoreWebView2.Navigate(e.Uri);
                }
            };

            _webView.CoreWebView2.NavigationStarting += (_, e) =>
            {
                if (!IsAllowedHost(e.Uri))
                {
                    e.Cancel = true;
                }
            };

            _webView.CoreWebView2.Navigate(StartUrl);
        }
    }
}
