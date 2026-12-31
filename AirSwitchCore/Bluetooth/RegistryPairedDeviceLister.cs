namespace AirSwitchCore.Bluetooth;

/// <summary>
/// Enumerates paired Bluetooth devices from the system registry. Windows stores each
/// paired device under HKLM\SYSTEM\CurrentControlSet\Control\Bluetooth\Devices, with
/// the key name being the device's Bluetooth address and the "Name" value holding the
/// friendly name. This is dependency-free (no WMI) and stable across renames because
/// the key name is the address.
/// </summary>
[System.Runtime.Versioning.SupportedOSPlatform("windows")]
public sealed class RegistryPairedDeviceLister : IPairedDeviceListing
{
    private const string DevicesKey =
        @"SYSTEM\CurrentControlSet\Control\Bluetooth\Devices";

    public IEnumerable<PairedDevice> PairedDevices()
    {
        var devices = new List<PairedDevice>();
        try
        {
            using var reg = Microsoft.Win32.Registry.LocalMachine;
            using var key = reg.OpenSubKey(DevicesKey);
            if (key is null)
            {
                return devices;
            }

            foreach (string address in key.GetSubKeyNames())
            {
                if (string.IsNullOrEmpty(address))
                {
                    continue;
                }

                string name = "";
                try
                {
                    using var deviceKey = key.OpenSubKey(address);
                    if (deviceKey is not null)
                    {
                        name = (string?)deviceKey.GetValue("Name") ?? "";
                    }
                }
                catch
                {
                    // A single unreadable subkey should not fail the whole listing.
                }

                devices.Add(new PairedDevice(name, address, IsConnected: false));
            }
        }
        catch
        {
            // Registry unavailable (e.g. running under a restricted token); return empty.
        }

        return devices;
    }
}

