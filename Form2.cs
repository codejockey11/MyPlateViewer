using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace MyPlateViewer
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        public async void InitializeWebView(String url)
        {
            WebView2 webView = new WebView2 { Dock = DockStyle.Fill };

            this.Controls.Add(webView);

            string userDataFolder = Path.Combine(
                Path.GetTempPath(),
                "MyPlateViewer",
                "WebView2Data");

            var env = await CoreWebView2Environment.CreateAsync(
                browserExecutableFolder: null,
                userDataFolder: userDataFolder,
                options: null);

            // Initialize the underlying Chromium engine
            await webView.EnsureCoreWebView2Async(env);

            // Navigate to a URL
            webView.CoreWebView2.Navigate(url);
        }
    }
}
