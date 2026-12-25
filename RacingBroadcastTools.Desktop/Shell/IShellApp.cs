using System.Diagnostics;

namespace RacingBroadcastTools.Desktop.Shell;

internal interface IShellApp
{
    string Name { get; }

    ProcessStartInfo CreateStartInfo();
}
