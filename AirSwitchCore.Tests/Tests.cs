using AirSwitchCore;
using AirSwitchCore.Audio;
using AirSwitchCore.Bluetooth;
using AirSwitchCore.Persistence;

public class SwitchTests : IPairedDeviceListing, ISelectedDeviceStore, IBluetoothConnecting, IAudioOutputSwitching
{
    readonly PairedDevice pods = new("Jim’s AIRPODS Pro", "A", false);
    readonly PairedDevice other = new("Sony", "B", true);
    public string? SelectedAddress { get; set; }
    public IEnumerable<PairedDevice> PairedDevices() => [other, pods];
    readonly List<string> calls = [];
    bool connect = true, output = true;
    public bool Connect(string address) { calls.Add("connect " + address); return connect; }
    public bool MakeDefaultOutput(string address, TimeSpan timeout)
    {
        Assert.Equal(TimeSpan.FromSeconds(15), timeout);
        calls.Add("audio " + address);
        return output;
    }

    [Theory]
    [InlineData("missing",true,true,SwitchResult.NoDevicePaired,"")]
    [InlineData("B",false,true,SwitchResult.Switched,"audio B")]
    [InlineData(null,true,true,SwitchResult.Switched,"connect A,audio A")]
    [InlineData("A",false,true,SwitchResult.ConnectFailed,"connect A")]
    [InlineData("A",true,false,SwitchResult.AudioDeviceTimeout,"connect A,audio A")]
    public void Switch(string? saved, bool connected, bool switched, SwitchResult result, string sequence)
    {
        SelectedAddress = saved;
        connect = connected;
        output = switched;
        var sut = new SwitchCoordinator(new DeviceLocator(this,this),this,this,TimeSpan.FromSeconds(15));
        Assert.Equal(result, sut.PerformSwitch());
        Assert.Equal(sequence, string.Join(",", calls));
        Assert.False(string.IsNullOrWhiteSpace(result.StatusText()));
    }

    [Fact] public void SavedWins() => Assert.Equal(other,AirPodsSelection.Choose(PairedDevices(),"B"));
    [Fact] public void Missing() => Assert.Null(AirPodsSelection.Choose(PairedDevices(),"C"));
    [Fact] public void Automatic() => Assert.Equal(pods,AirPodsSelection.Choose(PairedDevices(),null));
    [Fact] public void NoMatch() => Assert.Null(AirPodsSelection.Choose([other],null));
    [Fact] public void First() => Assert.Equal(pods,AirPodsSelection.Choose([pods,pods with { Address="C" }],null));
    [Fact] public void DuplicateNames() => Assert.Equal("C",AirPodsSelection.Choose([pods,pods with { Address="C" }],"C")?.Address);
    [Fact] public void AudioMatch() => Assert.Equal("Sony",AudioDeviceMatcher.FirstMatch(["TV","Sony"],"Sony"));
    [Fact] public void AudioMissing() => Assert.Null(AudioDeviceMatcher.FirstMatch(["TV"],"Sony"));
    [Fact] public void LocatorAuto() => Assert.Equal(pods,new DeviceLocator(this,this).Locate());
    [Fact] public void LocatorSaved() { SelectedAddress="B"; Assert.Equal(other,new DeviceLocator(this,this).Locate()); }

    [Theory]
    [InlineData(@"\\?\BTHENUM#{0000110b}_LOCALMFG&0002#7&abcdef&0&112233aabbcc_C00000000#{guid}", "11-22-33-AA-BB-CC")]
    [InlineData(@"BTHENUM\{guid}\7&abc&0&112233AABBCC_C00000000", "11-22-33-AA-BB-CC")]
    [InlineData(@"USB\something&112233AABBCC_", null)]
    [InlineData(@"BTHENUM\something&000000000000_", null)]
    public void Address(string path, string? expected) => Assert.Equal(expected,BluetoothAddress.FromFilter(path));
}

public class StoreTests : IDisposable
{
    readonly DirectoryInfo folder = Directory.CreateTempSubdirectory();
    FileSelectedDeviceStore Store => new(folder.FullName);
    [Fact] public void Default() => Assert.Null(Store.SelectedAddress);
    [Fact] public void Set() { var s=Store; s.SelectedAddress="A"; Assert.Equal("A",s.SelectedAddress); }
    [Fact] public void Clear() { Store.SelectedAddress="A"; Store.SelectedAddress=null; Assert.Null(Store.SelectedAddress); }
    [Fact] public void Reload() { Store.SelectedAddress="B"; Assert.Equal("B",Store.SelectedAddress); }
    public void Dispose() => folder.Delete(true);
}
