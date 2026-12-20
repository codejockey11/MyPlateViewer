using System;
using System.Windows.Forms;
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

            // Initialize the underlying Chromium engine
            await webView.EnsureCoreWebView2Async();

            // Navigate to a URL
            webView.CoreWebView2.Navigate(url);
        }
    }
}
