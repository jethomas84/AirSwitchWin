namespace AirSwitch;

static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        if (args is ["--diagnose", var path])
        {
            using var log = File.CreateText(path);
            try { WindowsAudio.Diagnose(log); return 0; }
            catch (Exception e) { log.WriteLine(e); return 1; }
        }
        ApplicationConfiguration.Initialize();
        using var mutex = new Mutex(true, @"Local\AirSwitchWin", out var first);
        if (!first) return 0;
        try
        {
            using var tray = new Tray();
            if (args is ["--smoke"])
            {
                bool ready = tray.ShortcutRegistered;
                Application.Idle += (_, _) => tray.ExitThread();
                Application.Run(tray);
                return ready ? 0 : 2;
            }
            Application.Run(tray);
            return 0;
        }
        catch (Exception e) { MessageBox.Show(e.Message, "AirSwitch"); return 1; }
    }
}

