using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;
using RacingBroadcastTools.Desktop.Hosting;

namespace RacingBroadcastTools.Desktop.Shell;

internal sealed class MainForm : Form
{
    private static readonly Color Background = Color.FromArgb(0x0F, 0x11, 0x17);

    private readonly IWebViewEnvironmentProvider environments;
    private readonly WebView2 webView;

    public MainForm(IWebViewEnvironmentProvider environments)
    {
        this.environments = environments;

        Text = "Racing Broadcast Tools";
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Background;
        Size = LogicalToDeviceUnits(new Size(1180, 860));
        MinimumSize = LogicalToDeviceUnits(new Size(760, 560));

        webView = new WebView2
        {
            Dock = DockStyle.Fill,
            DefaultBackgroundColor = Background,
        };
        Controls.Add(webView);
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        try
        {
            var environment = await environments.GetAsync();
            await webView.EnsureCoreWebView2Async(environment);
            webView.CoreWebView2.Navigate(DesktopEndpoints.Home.ToString());
        }
        catch (Exception ex)
        {
            MessageBox.Show($"WebView2 could not start. Is the WebView2 Runtime installed?\n\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
        }
    }
}
