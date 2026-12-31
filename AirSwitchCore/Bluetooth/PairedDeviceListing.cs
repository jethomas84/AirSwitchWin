namespace AirSwitchCore.Bluetooth;

/// <summary>
/// Enumerates the devices paired to this machine. Mirrors AirSwitchMac's
/// <c>PairedDeviceListing</c>.
/// </summary>
public interface IPairedDeviceListing
{
    /// <summary>
    /// Returns all currently-paired Bluetooth devices. Devices with an empty
    /// address are skipped.
    /// </summary>
    IEnumerable<PairedDevice> PairedDevices();
}
