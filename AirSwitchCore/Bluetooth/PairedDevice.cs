namespace AirSwitchCore.Bluetooth;

/// <summary>
/// A paired Bluetooth device identified by its stable address. The address is the
/// canonical identifier (format "xx-xx-xx-xx-xx-xx") and survives device renames,
/// so the user's selection is persisted by address rather than by name.
/// </summary>
public sealed record PairedDevice(string Name, string Address, bool IsConnected)
{
    public static readonly string EmptyAddress = "";
}

/// <summary>
/// Pure selection policy. An explicit saved address wins (and is never silently
/// replaced by a different device); otherwise the name heuristic applies.
/// Mirrors AirSwitchMac's <c>AirPodsSelection.choose</c>.
/// </summary>
public static class AirPodsSelection
{
    /// <summary>
    /// Chooses the target device. If <paramref name="savedAddress"/> is set, returns
    /// the device whose address matches it (or null if none is currently paired).
    /// Otherwise returns the first device whose name matches the AirPods heuristic.
    /// </summary>
    public static PairedDevice? Choose(IEnumerable<PairedDevice> devices, string? savedAddress)
    {
        if (savedAddress is not null)
        {
            return devices.FirstOrDefault(d => d.Address == savedAddress);
        }

        return devices.FirstOrDefault(d => AirPodsMatcher.IsAirPods(d.Name));
    }
}

/// <summary>
/// Name heuristic: a device name is treated as the user's AirPods when it contains
/// "airpods" (case-insensitive). Mirrors AirSwitchMac's <c>AirPodsMatcher.isAirPods</c>.
/// </summary>
public static class AirPodsMatcher
{
    public static bool IsAirPods(string name) =>
        name.ToLowerInvariant().Contains("airpods", StringComparison.Ordinal);
}
