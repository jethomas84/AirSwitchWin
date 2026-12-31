namespace AirSwitchCore.Audio;

/// <summary>
/// Matches a target device name against the list of available audio output device
/// names. Mirrors AirSwitchMac's <c>AudioDeviceMatcher</c>.
/// </summary>
public static class AudioDeviceMatcher
{
    /// <summary>
    /// Returns the first audio device name that exactly matches <paramref name="targetName"/>.
    /// </summary>
    public static string? FirstMatch(IEnumerable<string> deviceNames, string targetName) =>
        deviceNames.FirstOrDefault(n => n == targetName);
}

/// <summary>
/// Sets the default audio output device. Mirrors AirSwitchMac's
/// <c>AudioOutputSwitching</c>.
/// </summary>
public interface IAudioOutputSwitching
{
    /// <summary>
    /// Polls up to <paramref name="timeout"/> seconds for an output device identified by
    /// <paramref name="address"/>, then makes it the default output. Returns true if the
    /// switch succeeded.
    /// </summary>
    bool MakeDefaultOutput(string address, TimeSpan timeout);
}

