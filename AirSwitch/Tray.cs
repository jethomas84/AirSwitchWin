using System.Runtime.InteropServices;
using AirSwitchCore;
using AirSwitchCore.Bluetooth;
using AirSwitchCore.Persistence;
namespace AirSwitch;

sealed class Tray : ApplicationContext
{
    readonly WindowsAudio audio = new();
    readonly FileSelectedDeviceStore store = new();
    readonly ContextMenuStrip menu = new();
    readonly ToolStripMenuItem devices = new("Devices");
    readonly ToolStripMenuItem status = new("Ready") { Enabled = false };
    readonly ToolStripMenuItem run = new("Switch now");
    readonly Shortcut shortcut = new();
    readonly NotifyIcon icon;
    readonly Icon trayIcon;
    Form? settings;
    bool busy, closed;

    public bool ShortcutRegistered => shortcut.Registered;

    public Tray()
    {
        menu.Items.Add(status);
        menu.Items.Add(run);
        menu.Items.Add(devices);
        menu.Items.Add("Settings…", null, (_, _) => Settings());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Quit", null, (_, _) => ExitThread());
        run.Click += (_, _) => Switch();
        menu.Opening += (_, _) => RefreshDevices();
        using var source = new Icon(typeof(Tray), "AirSwitch.ico");
        trayIcon = new Icon(source, SystemInformation.SmallIconSize);
        icon = new NotifyIcon { Icon = trayIcon, Text = "AirSwitch", ContextMenuStrip = menu, Visible = true };
        icon.DoubleClick += (_, _) => Switch();
        shortcut.Pressed += Switch;
        try { shortcut.Load(); }
        catch (Exception e) { Notify(e.Message); }
        RefreshDevices();
    }

    void RefreshDevices()
    {
        try
        {
            run.ShortcutKeyDisplayString = shortcut.Label;
            devices.DropDownItems.Clear();
            var saved = store.SelectedAddress;
            void Add(string title, string? address)
            {
                var item = new ToolStripMenuItem(title.Replace("&", "&&")) { Checked = address == saved };
                item.Click += (_, _) => {
                    try { store.SelectedAddress = address; status.Text = "Selected " + title; }
                    catch (Exception e) { Notify(e.Message); }
                };
                devices.DropDownItems.Add(item);
            }
            Add("Auto-detect AirPods", null);
            var list = audio.PairedDevices().ToArray();
            foreach (var d in list)
                Add($"{d.Name} · {d.Address} {(d.IsConnected ? "(connected)" : "")}", d.Address);
            if (list.Length == 0) devices.DropDownItems.Add("No Bluetooth outputs found").Enabled = false;
            if (saved != null && !list.Any(d => d.Address == saved))
                devices.DropDownItems.Add($"Unavailable · {saved}").Enabled = false;
            devices.DropDownItems.Add("Bluetooth settings…", null, (_, _) => {
                try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("ms-settings:bluetooth") { UseShellExecute = true }); }
                catch (Exception e) { Notify(e.Message); }
            });
        }
        catch (Exception e) { status.Text = e.Message; }
    }

    async void Switch()
    {
        if (busy || closed) return;
        busy = true;
        run.Enabled = devices.Enabled = false;
        status.Text = "Switching…";
        try
        {
            var coordinator = new SwitchCoordinator(new DeviceLocator(audio, store), audio, audio, TimeSpan.FromSeconds(15));
            var result = await Task.Run(coordinator.PerformSwitch);
            Notify(result.StatusText());
        }
        catch (Exception e) { Notify("Switch failed. " + e.Message); }
        finally
        {
            busy = false;
            if (!closed) run.Enabled = devices.Enabled = true;
        }
    }

    void Notify(string text)
    {
        if (closed) return;
        status.Text = text;
        icon.ShowBalloonTip(2500, "AirSwitch", text, ToolTipIcon.Info);
    }

    void Settings()
    {
        if (settings is { IsDisposed: false }) { settings.Activate(); return; }
        var form = new Form { Text = "AirSwitch settings", ClientSize = new(380, 120),
            FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, StartPosition = FormStartPosition.CenterScreen };
        settings = form;
        var key = new TextBox { ReadOnly = true, Text = shortcut.Label, Bounds = new(16, 43, 348, 26) };
        var save = new Button { Text = "Save", Bounds = new(266, 80, 98, 30), Enabled = false };
        Keys pending = Keys.None;
        key.KeyDown += (_, e) => {
            e.SuppressKeyPress = true;
            if (e.KeyCode == Keys.Escape) { form.Close(); return; }
            if (!Shortcut.Valid(e.KeyData)) return;
            pending = e.KeyData;
            key.Text = Shortcut.Display(pending);
            save.Enabled = true;
        };
        save.Click += (_, _) => {
            try { shortcut.Save(pending); status.Text = "Ready"; form.Close(); }
            catch (Exception e) { MessageBox.Show(form, e.Message, "AirSwitch"); }
        };
        form.Controls.AddRange([key, save, new Label { Text = "Press Ctrl or Alt with a letter or number. Shift is optional.", AutoSize = true, Location = new(16, 14) }]);
        form.Show();
    }

    protected override void ExitThreadCore()
    {
        closed = true;
        settings?.Close();
        shortcut.Close();
        icon.Dispose();
        trayIcon.Dispose();
        menu.Dispose();
        base.ExitThreadCore();
    }
}

sealed class Shortcut : NativeWindow
{
    [DllImport("user32.dll")] static extern bool RegisterHotKey(nint window, int id, uint modifiers, uint key);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(nint window, int id);
    readonly string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AirSwitch", "shortcut.txt");
    Keys current;
    int id;
    public event Action? Pressed;
    public bool Registered => id != 0;
    public string Label => current == Keys.None ? "Unassigned" : Display(current);
    public static string Display(Keys keys) => new KeysConverter().ConvertToInvariantString(keys) ?? "";
    public static bool Valid(Keys keys) => (keys & (Keys.Control | Keys.Alt)) != 0 &&
        (keys & Keys.KeyCode) is >= Keys.A and <= Keys.Z or >= Keys.D0 and <= Keys.D9;

    public void Load()
    {
        CreateHandle(new CreateParams { Parent = new IntPtr(-3) });
        var keys = Keys.Control | Keys.Alt | Keys.A;
        if (File.Exists(path) && int.TryParse(File.ReadAllText(path), out var value) && Valid((Keys)value))
            keys = (Keys)value;
        Save(keys, false);
    }

    public void Save(Keys keys, bool persist = true)
    {
        if (keys == current) return;
        int next = id == 1 ? 2 : 1;
        uint flags = 0x4000u | (keys.HasFlag(Keys.Control) ? 2u : 0) |
            (keys.HasFlag(Keys.Alt) ? 1u : 0) | (keys.HasFlag(Keys.Shift) ? 4u : 0);
        if (!RegisterHotKey(Handle, next, flags, (uint)(keys & Keys.KeyCode)))
            throw new InvalidOperationException($"{Display(keys)} unavailable. Choose another shortcut in Settings.");
        try { if (persist) File.WriteAllText(path, ((int)keys).ToString()); }
        catch { UnregisterHotKey(Handle, next); throw; }
        if (id != 0) UnregisterHotKey(Handle, id);
        current = keys;
        id = next;
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x312 && m.WParam == id) Pressed?.Invoke();
        base.WndProc(ref m);
    }

    public void Close()
    {
        if (id != 0) UnregisterHotKey(Handle, id);
        DestroyHandle();
    }
}


