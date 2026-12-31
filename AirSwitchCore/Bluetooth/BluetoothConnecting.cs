namespace AirSwitchCore.Bluetooth;

/// <summary>
/// Connects a paired Bluetooth device. Mirrors AirSwitchMac's <c>BluetoothConnecting</c>.
/// </summary>
public interface IBluetoothConnecting
{
    /// <summary>
    /// Connects the paired device with the given Bluetooth address. Returns true on
    /// success (including when the device is already connected).
    /// </summary>
    bool Connect(string address);
}
