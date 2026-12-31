namespace AirSwitchCore.Persistence;

/// <summary>
/// Persists the user's selected Bluetooth device. Mirrors AirSwitchMac's
/// <c>SelectedDeviceStoring</c>.
/// </summary>
public interface ISelectedDeviceStore
{
    /// <summary>
    /// The Bluetooth address of the user-selected device, or null for
    /// name-heuristic auto-detect.
    /// </summary>
    string? SelectedAddress { get; set; }
}

/// <summary>
/// Persists the selected device address in the user's application data folder via a
/// small file (mirrors AirSwitchMac's UserDefaults-backed store, which has no direct
/// Windows equivalent without extra dependencies).
/// </summary>
public sealed class FileSelectedDeviceStore : ISelectedDeviceStore
{
    private readonly string _filePath;

    public FileSelectedDeviceStore(string? folder = null)
    {
        // Isolate the persistence location so tests can point it at a temp dir.
        string baseDir = folder ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "AirSwitch");
        Directory.CreateDirectory(baseDir);
        _filePath = Path.Combine(baseDir, "selected-device-address.txt");
    }

    public string? SelectedAddress
    {
        get
        {
            if (!File.Exists(_filePath))
            {
                return null;
            }
            string? value = File.ReadAllText(_filePath).Trim();
            return string.IsNullOrEmpty(value) ? null : value;
        }
        set
        {
            if (value is not null)
            {
                File.WriteAllText(_filePath, value);
            }
            else
            {
                if (File.Exists(_filePath))
                {
                    File.Delete(_filePath);
                }
            }
        }
    }
}
