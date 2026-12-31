using System.Diagnostics;
using System.Runtime.InteropServices;
using AirSwitchCore.Audio;
using AirSwitchCore.Bluetooth;
namespace AirSwitch;

sealed class WindowsAudio : IPairedDeviceListing, IBluetoothConnecting, IAudioOutputSwitching
{
    record Output(PairedDevice Device, string Id, string Filter);
    const int Active = 1, Unplugged = 8;
    static T Create<T>(string clsid) =>
        (T)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid(clsid), true)!)!;
    static IDevices Devices() => Create<IDevices>("BCDE0395-E52F-467C-8E3D-C4579291692E");
    static IPolicy Policy() => Create<IPolicy>("870AF99C-171D-4F9E-AF0D-E63DF40C2BC9");

    [DllImport("ole32.dll")]
    static extern int PropVariantClear(ref Variant value);

    static string Read(IEndpoint endpoint, Key key)
    {
        endpoint.OpenPropertyStore(0, out var properties);
        properties.GetValue(key, out var value);
        try { return value.Type == 31 ? Marshal.PtrToStringUni(value.Pointer) ?? "" : ""; }
        finally { PropVariantClear(ref value); }
    }

    static T Activate<T>(IEndpoint endpoint)
    {
        endpoint.Activate(typeof(T).GUID, 23, 0, out var result);
        return (T)result;
    }

    static List<Output> Scan(TextWriter? log = null)
    {
        var devices = Devices();
        devices.EnumAudioEndpoints(0, Active | Unplugged, out var endpoints);
        endpoints.GetCount(out var count);
        log?.WriteLine($"Render endpoints: {count}");
        var outputs = new List<Output>();
        for (uint i = 0; i < count; ++i)
        {
            try
            {
                endpoints.Item(i, out var endpoint);
                endpoint.GetState(out var state);
                endpoint.GetId(out var id);
                var name = Read(endpoint, new(new("A45C254E-DF1C-4EFD-8020-67D146A850E0"), 14));
                Activate<ITopology>(endpoint).GetConnector(0, out var connector);
                connector.GetDeviceIdConnectedTo(out var filter);
                var address = BluetoothAddress.FromFilter(filter);
                if (address == null)
                {
                    devices.GetDevice(filter, out var adapter);
                    address = BluetoothAddress.FromFilter(Read(adapter, new(new("78C34FC8-104A-4ACA-9EA4-524D52996E57"), 256)));
                }
                log?.WriteLine($"{name} state={state} Bluetooth={address != null}");
                if (address != null)
                    outputs.Add(new(new(name, address, state == Active), id, filter));
            }
            catch (Exception e) { log?.WriteLine($"Endpoint {i}: {e.Message}"); }
        }
        return outputs;
    }

    public static void Diagnose(TextWriter log)
    {
        Scan(log);
        var policy = Policy();
        _ = (IPolicy)(object)policy;
        log.WriteLine("Policy interface available");
    }

    public IEnumerable<PairedDevice> PairedDevices() =>
        Scan().Select(o => o.Device).OrderByDescending(d => d.IsConnected).DistinctBy(d => d.Address);

    public bool Connect(string address)
    {
        try
        {
            var output = Scan().FirstOrDefault(o => o.Device.Address == address);
            if (output == null) return false;
            if (output.Device.IsConnected) return true;
            Devices().GetDevice(output.Filter, out var filter);
            var request = new KsProperty {
                Set = new("7FA06C40-B8F6-4C7E-8556-E8C33A12E54D"),
                Id = 0, Flags = 1 // ONESHOT_RECONNECT uses KSPROPERTY_TYPE_GET
            };
            Activate<IKsControl>(filter).KsProperty(request, Marshal.SizeOf<KsProperty>(), 0, 0, out _);
            return true; // Driver accepted the request. Wait for active audio below.
        }
        catch (COMException) { return false; }
    }

    public bool MakeDefaultOutput(string address, TimeSpan timeout)
    {
        var timer = Stopwatch.StartNew();
        do
        {
            var target = Scan().FirstOrDefault(o => o.Device.Address == address && o.Device.IsConnected);
            if (target != null)
            {
                var policy = Policy();
                var devices = Devices();
                foreach (int role in new[] { 0, 1 }) // Console and multimedia, leave calls alone
                {
                    policy.SetDefaultEndpoint(target.Id, role);
                    devices.GetDefaultAudioEndpoint(0, role, out var current);
                    current.GetId(out var actual);
                    if (actual != target.Id) throw new InvalidOperationException("Windows did not keep the new default output.");
                }
                return true;
            }
            Thread.Sleep(400);
        } while (timer.Elapsed < timeout);
        return false;
    }
}
