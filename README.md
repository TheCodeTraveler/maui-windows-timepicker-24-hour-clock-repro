# .NET MAUI: `TimePicker` shows a 12-hour clock on Windows for German users

```csharp
// The default Format is "t", the short time pattern. In de-DE that is HH:mm
new TimePicker { Time = new TimeSpan(19, 5, 0) };
```

On Windows, this `TimePicker` uses a 12-hour clock. For a German user it shows `7 05 .`, with no AM or PM. 07:05 shows `7 05`, so only a full stop tells evening from morning.

.NET MAUI sets `ClockIdentifier` to `12HourClock` for every `Format` without an uppercase `H`. A plain WinUI `TimePicker` follows the user's clock.

Reported as https://github.com/dotnet/maui/issues/42474.

## Run it

On Windows, with the .NET 11 SDK (11.0.100 or a later 11.0.1xx):

```powershell
dotnet workload install maui-windows --version 11.0.100.1
dotnet build -c Release
```

The bug needs a user with a 24-hour clock. If yours has a 12-hour clock, switch first. This switches back when you close the app:

```powershell
$originalCulture = (Get-Culture).Name
Set-Culture de-DE
Start-Process .\bin\Release\net11.0-windows10.0.19041.0\win-x64\TimePickerRepro.exe -Wait
Set-Culture $originalCulture
```

The automated run also sets the language list and the home location to Germany. I haven't run it with the regional format alone.

The page shows the expected clock, and what each picker does:

| Picker | German user | American user |
| --- | --- | --- |
| Default `Format`, 19:05 | Bug: 12-hour clock, shows `7 05 .` | 7 05 PM |
| Default `Format`, 07:05 | Bug: 12-hour clock, shows `7 05` | 7 05 AM |
| Control: `Format = "HH:mm"` | 19 05 | 19 05 |
| Workaround: `Format` = the culture's `ShortTimePattern` | 19 05 | 7 05 PM |
| Control: plain WinUI `TimePicker` | 19 05 | 7 05 PM |

## Workaround

```csharp
if (OperatingSystem.IsWindows())
{
	timePicker.Format = CultureInfo.CurrentCulture.DateTimeFormat.ShortTimePattern;
}
```

Keep the check when the app also runs on Android. There, the default `"t"` follows the device's clock setting, and in cultures such as `es-ES` the pattern is `H:mm`, which opens a clock with AM and PM: https://github.com/dotnet/maui/issues/42477

## Automated run

[The workflow](.github/workflows/repro.yml) runs the app on a GitHub `windows-latest` runner as an `en-US` and as a `de-DE` user. It is green only when the bug shows for `de-DE`, the controls are clean and the workaround works.

[`ci/run.ps1`](ci/run.ps1) changes the time zone, regional format, language list and home location, and puts them back.

It uploads each run's log, a picture of the screen and the package versions.

## Versions

- .NET SDK 11.0.101, workload set 11.0.100.1
- Microsoft.Maui.Controls 11.0.20
- Microsoft.WindowsAppSDK 2.5.1 (Microsoft.WindowsAppSDK.WinUI 2.3.9)
