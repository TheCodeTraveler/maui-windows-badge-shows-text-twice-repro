# Runs the cases of one leg and counts how often the item's text is on the screen, in the UI Automation tree
param([Parameter(Mandatory)][ValidateSet('bug', 'control', 'workaround')][string]$Leg)

$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/common.ps1"

$legs = @{
    'bug'        = @{ 'text-badge' = 2; 'text-dot' = 2 }
    'control'    = @{ 'text-no-badge' = 1 }
    'workaround' = @{ 'icon-badge' = 1 }
}
$failed = $false

# The raw view, because WinUI keeps a button's own label out of the other views
function Get-Texts($element) {
    $walker = [System.Windows.Automation.TreeWalker]::RawViewWalker
    for ($child = $walker.GetFirstChild($element); $child; $child = $walker.GetNextSibling($child)) {
        $current = $child.Current
        if ($current.ControlType -eq [System.Windows.Automation.ControlType]::Text -and $current.Name -ceq 'Notes' -and -not $current.IsOffscreen -and $current.BoundingRectangle.Width -gt 0) {
            "$($current.ClassName) $($current.BoundingRectangle)"
        }
        Get-Texts $child
    }
}

foreach ($case in $legs[$Leg].Keys | Sort-Object) {
    $log = "$results/$case.log"
    $app = Start-Repro $case $log
    $window = [System.Windows.Automation.AutomationElement]::FromHandle($app.MainWindowHandle)
    $texts = @(Get-Texts $window)
    $screen = Get-Screen
    $screen.Save("$results/$case-screen.png", [System.Drawing.Imaging.ImageFormat]::Png)
    $origin = New-Object Native+Point
    [Native]::ClientToScreen($app.MainWindowHandle, [ref]$origin) | Out-Null
    Save-Crop $screen ($origin.X + 400) ($origin.Y) 300 100 "$results/$case-toolbar.png"
    $screen.Dispose()
    Stop-Process -Id $app.Id -Force
    Start-Sleep 2

    Write-Host "--- $case"
    Get-Content $log | Write-Host
    $texts | ForEach-Object { "UIA case=$case Text 'Notes' $_" } | Tee-Object -FilePath "$results/results.txt" -Append
    "RESULT case=$case textsOnScreen=$($texts.Count), expected $($legs[$Leg][$case])" | Tee-Object -FilePath "$results/results.txt" -Append
    if ($texts.Count -ne $legs[$Leg][$case]) { $failed = $true }
}

if ($failed) { exit 1 }
