$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$project = Join-Path $root 'src/Planner.Desktop/Planner.Desktop.csproj'
$output = Join-Path $root 'dist/ProjectResourcePlanner-win-x64'
dotnet publish $project -c Release -r win-x64 --self-contained true -o $output
if ($LASTEXITCODE -ne 0) { throw 'Desktop publish failed.' }
foreach ($asset in @('wwwroot/_framework/blazor.webview.js', 'wwwroot/_framework/blazor.modules.json')) {
    if (!(Test-Path (Join-Path $output $asset))) { throw "Published asset missing: $asset" }
}
Write-Host "Open $output\ProjectResourcePlanner.exe"
