namespace AirSwitchCore;

using AirSwitchCore.Audio;
using AirSwitchCore.Bluetooth;

/// <summary>
/// Orchestrates the switch flow: locate the target device, connect it if needed, then
/// make it the default audio output. Produces a single <see cref="SwitchResult"/>.
/// Mirrors AirSwitchMac's <c>SwitchCoordinator</c>.
/// </summary>
public sealed class SwitchCoordinator
{
    private readonly IAirPodsLocating _locator;
    private readonly IBluetoothConnecting _connector;
    private readonly IAudioOutputSwitching _switcher;
    private readonly TimeSpan _timeout;

    public SwitchCoordinator(
        IAirPodsLocating locator,
        IBluetoothConnecting connector,
        IAudioOutputSwitching switcher,
        TimeSpan timeout)
    {
        _locator = locator;
        _connector = connector;
        _switcher = switcher;
        _timeout = timeout;
    }

    /// <summary>
    /// Synchronous; callers run this off the UI thread and post the result back.
    /// </summary>
    public SwitchResult PerformSwitch()
    {
        if (_locator.Locate() is not { } device)
        {
            return SwitchResult.NoDevicePaired;
        }

        if (!device.IsConnected)
        {
            if (!_connector.Connect(device.Address))
            {
                return SwitchResult.ConnectFailed;
            }
        }

        if (!_switcher.MakeDefaultOutput(device.Address, _timeout))
        {
            return SwitchResult.AudioDeviceTimeout;
        }

        return SwitchResult.Switched;
    }


}

