namespace AirSwitchCore;

/// <summary>
/// Terminal outcomes of a switch, each mapping to a human-readable status string shown
/// in the tray menu. Mirrors AirSwitchMac's <c>SwitchResult</c>.
/// </summary>
public enum SwitchResult
{
    Switched,
    NoDevicePaired,
    ConnectFailed,
    AudioDeviceTimeout,
}

public static class SwitchResultExtensions
{
    public static string StatusText(this SwitchResult result) => result switch
    {
        SwitchResult.Switched => "Switched to device ✓",
        SwitchResult.NoDevicePaired => "Target unavailable. Check Devices or pairing.",
        SwitchResult.ConnectFailed => "Couldn't connect",
        SwitchResult.AudioDeviceTimeout => "Timed out waiting for Bluetooth audio",
        _ => "",
    };
}

