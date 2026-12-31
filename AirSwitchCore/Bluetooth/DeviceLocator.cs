using AirSwitchCore.Persistence;
namespace AirSwitchCore.Bluetooth;

public sealed class DeviceLocator(IPairedDeviceListing listing, ISelectedDeviceStore store) : IAirPodsLocating
{
    public PairedDevice? Locate() => AirPodsSelection.Choose(listing.PairedDevices(), store.SelectedAddress);
}
