using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;
using RacingBroadcastTools.Desktop.Hosting;

namespace RacingBroadcastTools.Desktop.Shell;

internal sealed class OverlayForm : Form
{
    private const int ClickThroughStyles = NativeMethods.WS_EX_TRANSPARENT | NativeMethods.WS_EX_LAYERED | NativeMethods.WS_EX_NOACTIVATE;

    private readonly IWebViewEnvironmentProvider environments;
    private readonly WebView2 webView;
    private bool interactive;

    public OverlayForm(IWebViewEnvironmentProvider environments, Screen screen)
    {
        this.environments = environments;

        AutoScaleMode = AutoScaleMode.None;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        Bounds = screen.Bounds;
        BackColor = Color.Black;
        Text = "Racing Broadcast Tools overlay";

        webView = new WebView2
        {
            Dock = DockStyle.Fill,
            DefaultBackgroundColor = Color.Transparent,
        };
        Controls.Add(webView);
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var parameters = base.CreateParams;
            parameters.ExStyle |= NativeMethods.WS_EX_TOPMOST | NativeMethods.WS_EX_TOOLWINDOW | NativeMethods.WS_EX_NOREDIRECTIONBITMAP;

            if (!interactive)
                parameters.ExStyle |= ClickThroughStyles;

            return parameters;
        }
    }

    public void SetInteractive(bool value)
    {
        if (interactive == value)
            return;

        interactive = value;

        if (IsHandleCreated)
        {
            NativeMethods.SetExtendedStyle(Handle,
                add: value ? 0 : ClickThroughStyles,
                remove: value ? ClickThroughStyles : 0);
        }
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        try
        {
            var environment = await environments.GetAsync();
            await webView.EnsureCoreWebView2Async(environment);

            var settings = webView.CoreWebView2.Settings;
            settings.AreDefaultContextMenusEnabled = false;
            settings.AreBrowserAcceleratorKeysEnabled = false;
            settings.IsZoomControlEnabled = false;
            settings.IsStatusBarEnabled = false;

            webView.CoreWebView2.Navigate(OverlayUrl());
        }
        catch (Exception ex)
        {
            MessageBox.Show($"The overlay window could not start WebView2.\n\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private string OverlayUrl()
    {
        var scale = DeviceDpi / 96d;
        var width = ClientSize.Width / scale;
        var height = ClientSize.Height / scale;

        return FormattableString.Invariant($"{DesktopEndpoints.Overlay}?editable=true&vw={width:0.##}&vh={height:0.##}");
    }
}
