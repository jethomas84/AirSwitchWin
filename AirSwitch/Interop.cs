using System.Runtime.InteropServices;
namespace AirSwitch;

// Unused slots preserve native vtable order. COM failures surface as exceptions.
[ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IDevices
{
    void EnumAudioEndpoints(int flow, int states, out IEndpoints endpoints);
    void GetDefaultAudioEndpoint(int flow, int role, out IEndpoint endpoint);
    void GetDevice([MarshalAs(UnmanagedType.LPWStr)] string id, out IEndpoint device);
}

[ComImport, Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IEndpoints
{
    void GetCount(out uint count);
    void Item(uint index, out IEndpoint device);
}

[ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IEndpoint
{
    void Activate(in Guid type, int context, nint parameters, [MarshalAs(UnmanagedType.IUnknown)] out object result);
    void OpenPropertyStore(int mode, out IProperties store);
    void GetId([MarshalAs(UnmanagedType.LPWStr)] out string id);
    void GetState(out int state);
}

[StructLayout(LayoutKind.Sequential)]
struct Key(Guid guid, int id)
{
    public Guid Guid = guid;
    public int Id = id;
}

[StructLayout(LayoutKind.Explicit, Size=24)]
struct Variant
{
    [FieldOffset(0)] public ushort Type;
    [FieldOffset(8)] public nint Pointer;
}

[ComImport, Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IProperties
{
    void GetCount();
    void GetAt();
    void GetValue(in Key key, out Variant value);
}

[ComImport, Guid("2A07407E-6497-4A18-9787-32F79BD0D98F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface ITopology
{
    void GetConnectorCount();
    void GetConnector(uint index, out IConnector connector);
}

[ComImport, Guid("9C2C4058-23F5-41DE-877A-DF3AF236A09E"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IConnector
{
    void GetTypeSlot();
    void GetDataFlow();
    void ConnectTo();
    void Disconnect();
    void IsConnected();
    void GetConnectedTo();
    void GetConnectorIdConnectedTo();
    void GetDeviceIdConnectedTo([MarshalAs(UnmanagedType.LPWStr)] out string id);
}

[StructLayout(LayoutKind.Sequential)]
struct KsProperty
{
    public Guid Set;
    public uint Id, Flags;
}

[ComImport, Guid("28F54685-06FD-11D2-B27A-00A0C9223196"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IKsControl
{
    void KsProperty(in KsProperty property, int length, nint data, int size, out int returned);
}

// Undocumented Windows policy interface.
[ComImport, Guid("F8679F50-850A-41CF-9C72-430F290290C8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IPolicy
{
    void GetMixFormat();
    void GetDeviceFormat();
    void ResetDeviceFormat();
    void SetDeviceFormat();
    void GetProcessingPeriod();
    void SetProcessingPeriod();
    void GetShareMode();
    void SetShareMode();
    void GetPropertyValue();
    void SetPropertyValue();
    void SetDefaultEndpoint([MarshalAs(UnmanagedType.LPWStr)] string id, int role);
}
