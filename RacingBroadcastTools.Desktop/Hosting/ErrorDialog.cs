using System.Runtime.InteropServices;

namespace RacingBroadcastTools.Desktop.Hosting;

internal static class ErrorDialog
{
    private const string Title = "Racing Broadcast Tools";
    private const uint ErrorIcon = 0x10;

    public static void Show(string message)
    {
        Console.Error.WriteLine(message);

        if (OperatingSystem.IsWindows())
            MessageBox(IntPtr.Zero, message, Title, ErrorIcon);
    }

    [DllImport("user32.dll", EntryPoint = "MessageBoxW", CharSet = CharSet.Unicode)]
    private static extern int MessageBox(IntPtr owner, string text, string caption, uint type);
}
