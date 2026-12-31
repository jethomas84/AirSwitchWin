using System.Text.RegularExpressions;
namespace AirSwitchCore.Bluetooth;

public static class BluetoothAddress
{
    public static string? FromFilter(string path)
    {
        // Classic stereo filters expose the remote address in their PnP instance path.
        var match = Regex.Match(path, @"(?i)BTHENUM[\\#].*?&([0-9a-f]{12})(?:_|[\\#]|$)");
        if (!match.Success || match.Groups[1].Value == "000000000000") return null;
        return string.Join("-", match.Groups[1].Value.ToUpperInvariant().Chunk(2).Select(pair => new string(pair)));
    }
}
