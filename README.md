# AirSwitch for Windows

Run dist\AirSwitch\AirSwitch.exe with its adjacent files intact. Other PCs need the .NET 10 Desktop Runtime. The app lives in the notification area, sometimes under the overflow arrow.

1. Enable Bluetooth and pair your headphones in Windows Settings. If Bluetooth is missing, check for an enabled adapter and its driver.
2. Right-click AirSwitch and open Devices. Auto-detect uses the first matching AirPods output, preferring connected devices. Select a specific entry to save its Bluetooth address. If it disappears the app waits for you to choose another.
3. Press Ctrl+Alt+A, double-click the icon or choose Switch now. The app requests a reconnect if needed and waits up to 15 seconds for active audio. It changes console and multimedia playback defaults, leaving the communications default and microphone alone. Apps pinned to specific outputs can ignore the change.
4. Check the menu status for the result. To change the shortcut open Settings, press Ctrl or Alt with a letter or digit, optionally add Shift, and click Save. A conflicting combination leaves the previous shortcut intact.
5. Quit from the menu. Settings persist in %APPDATA%\AirSwitch. Start the app manually after signing in.

## Native API verification checklist

The release passed 23 core tests. A local scan read eight render endpoints and loaded the policy interface. No Bluetooth hardware was reported. Live reconnect and default changes still need a hardware test.

- Confirm a paired, disconnected classic Bluetooth stereo device appears under Devices. Enumeration uses MMDevice topology and BTHENUM addresses. LE Audio, USB dongles, disabled outputs and drivers without a recognizable address may be absent.
- Start playback on speakers, trigger the shortcut and verify the selected output in Windows Sound settings. Repeat while connected and after restarting AirSwitch.
- Turn the headset off and check for a connection error or timeout. If needed, connect manually in Windows and retry. The driver can accept a reconnect request without establishing a connection.
- Run the read-only diagnostic below to inspect endpoint names and states (1 active, 8 unplugged). Windows default selection uses undocumented IPolicyConfig and could change with Windows updates.

## Development

Use the .NET 10 SDK on Windows from the solution folder.

    dotnet build -m:1 -c Release
    dotnet test -m:1 -c Release --no-build
    dotnet publish AirSwitch -c Release -o dist/AirSwitch
    dotnet dist/AirSwitch/AirSwitch.dll --diagnose scan.txt

With AirSwitch closed, the --smoke option starts the tray, registers the shortcut and exits on idle. Exit code 2 indicates an unavailable shortcut.

Driver reference: https://learn.microsoft.com/en-us/windows-hardware/drivers/audio/ksproperty-oneshot-reconnect
