namespace AirSwitchCore.Bluetooth;

/// <summary>
/// Resolves the user's target device for a switch. Returns the device to connect
/// to (an explicit saved selection, or the name-heuristic match), or null when no
/// target can be resolved. Mirrors AirSwitchMac's <c>AirPodsLocating</c>.
/// </summary>
public interface IAirPodsLocating
{
    /// <summary>
    /// Returns the user's target device (saved selection or name heuristic), or null.
    /// </summary>
    PairedDevice? Locate();
}
