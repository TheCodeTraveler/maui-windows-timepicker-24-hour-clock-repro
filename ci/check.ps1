# Passes only when the bug shows, the controls are clean and the workaround works
# usage: check.ps1 -Results <folder with the logs of run.ps1>
param([string]$Results)

$script:failed = $false

function Write-Check($description, $passed) {
    if ($passed) { "OK   $description" }
    else {
        "FAIL $description"
        $script:failed = $true
    }
}

# The clock and the shown text of one picker, or nothing when the run didn't finish
function Read-Picker($culture, $picker) {
    $log = "$Results/$culture.log"
    if (-not (Test-Path $log) -or -not (Select-String -Path $log -Pattern "^REPRO $culture DONE$" -Quiet)) { return }
    $line = Select-String -Path $log -Pattern "^REPRO $culture RESULT picker=$picker .* ClockIdentifier=(\S+) shown=`"(.*)`"$"
    if ($line) {
        [pscustomobject]@{ Clock = $line.Matches[0].Groups[1].Value; Shown = $line.Matches[0].Groups[2].Value }
    }
}

function Test-Picker($description, $culture, $picker, $clock, $shownPattern) {
    $observed = Read-Picker $culture $picker
    Write-Check $description ($observed -and $observed.Clock -eq $clock -and $observed.Shown -match $shownPattern)
}

Test-Picker 'BUG: de-DE, default Format, 19:05 is on a 12-hour clock' 'de-DE' 'default-evening' '12HourClock' '^7 05 \.$'
Test-Picker 'BUG: de-DE, default Format, 07:05 is on a 12-hour clock' 'de-DE' 'default-morning' '12HourClock' '^7 05 $'

$evening = Read-Picker 'de-DE' 'default-evening'
$morning = Read-Picker 'de-DE' 'default-morning'
Write-Check 'BUG: de-DE, only a full stop tells 19:05 from 07:05' ($evening -and $morning -and $evening.Shown -ceq "$($morning.Shown).")

Test-Picker 'CONTROL: de-DE, Format HH:mm shows 19 05' 'de-DE' 'HHmm' '24HourClock' '^19 05$'
Test-Picker 'CONTROL: de-DE, a plain WinUI TimePicker shows 19 05' 'de-DE' 'plain-winui' '24HourClock' '^19 05$'
Test-Picker 'CONTROL: en-US, default Format keeps the 12-hour clock, 7 05 PM' 'en-US' 'default-evening' '12HourClock' '^7 05 PM$'
Test-Picker 'CONTROL: en-US, default Format keeps the 12-hour clock, 7 05 AM' 'en-US' 'default-morning' '12HourClock' '^7 05 AM$'
Test-Picker 'CONTROL: en-US, a plain WinUI TimePicker shows 7 05 PM' 'en-US' 'plain-winui' '12HourClock' '^7 05 PM$'
Test-Picker 'FIX: de-DE, Format = ShortTimePattern shows 19 05' 'de-DE' 'workaround' '24HourClock' '^19 05$'
Test-Picker 'FIX: en-US, Format = ShortTimePattern keeps 7 05 PM' 'en-US' 'workaround' '12HourClock' '^7 05 PM$'

if ($script:failed) { exit 1 }
