# Runs the app once as an American and once as a German user, and takes a picture of the screen
# usage: run.ps1 -Exe <TimePickerRepro.exe> -Output <folder>
# It changes the user's time zone, regional format, language list and home location, and puts them back
param([string]$Exe, [string]$Output)

$ErrorActionPreference = 'Stop'
New-Item -ItemType Directory -Force $Output | Out-Null
$Output = (Resolve-Path $Output).Path
$Exe = (Resolve-Path $Exe).Path
Add-Type -AssemblyName System.Drawing, System.Windows.Forms

function Save-Screen($name) {
    try {
        $bounds = [System.Windows.Forms.Screen]::PrimaryScreen.Bounds
        $bitmap = [System.Drawing.Bitmap]::new($bounds.Width, $bounds.Height)
        $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
        $graphics.CopyFromScreen(0, 0, 0, 0, $bitmap.Size)
        $bitmap.Save("$Output/$name.png", [System.Drawing.Imaging.ImageFormat]::Png)
        $graphics.Dispose()
        $bitmap.Dispose()
    }
    catch { Write-Host "No picture for $name`: $_" }
}

function Invoke-App($culture) {
    $log = "$Output/$culture.log"
    Set-Content $log $null
    $env:REPRO_LOG = $log
    $process = Start-Process $Exe -PassThru
    $handle = $process.Handle # without it, ExitCode stays empty
    $pictured = $false
    $deadline = (Get-Date).AddSeconds(90)
    while (-not $process.HasExited -and (Get-Date) -lt $deadline) {
        if (-not $pictured -and (Select-String -Path $log -Pattern ' PICTURE$' -Quiet)) {
            Start-Sleep 1
            Save-Screen $culture
            $pictured = $true
        }
        Start-Sleep -Milliseconds 200
    }
    if (-not $process.HasExited) {
        Save-Screen "$culture-timeout"
        Stop-Process -Id $process.Id -Force
        Add-Content $log "REPRO $culture TIMEOUT"
    }
    $process.WaitForExit()
    Add-Content $log ('REPRO {0} EXIT 0x{1:X8}' -f $culture, $process.ExitCode)
    Get-Content $log | Write-Host
}

# A German user has all three: the regional format, the language list and the home location
function Set-UserRegion($culture) {
    Set-Culture $culture
    Set-WinUserLanguageList $culture -Force
    Set-WinHomeLocation -GeoId ([System.Globalization.RegionInfo]::new($culture).GeoId)
}

$originalTimeZone = tzutil /g
$originalCulture = (Get-Culture).Name
$originalLanguages = @((Get-WinUserLanguageList).LanguageTag)
$originalHomeLocation = (Get-WinHomeLocation).GeoId
try {
    tzutil /s 'UTC'
    foreach ($culture in 'en-US', 'de-DE') {
        Set-UserRegion $culture
        Invoke-App $culture
    }
}
finally {
    tzutil /s $originalTimeZone
    Set-Culture $originalCulture
    Set-WinUserLanguageList $originalLanguages -Force
    Set-WinHomeLocation -GeoId $originalHomeLocation
    Remove-Item Env:REPRO_LOG -ErrorAction SilentlyContinue
}
