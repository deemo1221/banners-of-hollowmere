# Builds the Unity version for Windows and puts the playable game in unity/Play.
# Run it on a Windows PC with Unity installed, from a copy of the repository that is not open in Unity:
#   powershell -ExecutionPolicy Bypass -File tools\unity\publish-play.ps1
param([string]$Unity = "")
$ErrorActionPreference = "Stop"
$root = (Resolve-Path "$PSScriptRoot\..\..").Path
$project = "$root\unity"; $build = "$project\Builds\Windows"; $play = "$project\Play"

if (-not $Unity) {
  $found = Get-ChildItem "$env:ProgramFiles\Unity\Hub\Editor\6000.3.*\Editor\Unity.exe" -ErrorAction SilentlyContinue |
    Sort-Object { [int](($_.Directory.Parent.Name -split '\.')[2] -replace '[a-z].*$', '') } | Select-Object -Last 1
  if (-not $found) { throw "Unity 6.3 was not found. Give its path with -Unity." }
  $Unity = $found.FullName
}

$source = Get-Content "$project\Assets\Hollowmere\Sim\Recorder.cs" -Raw
if ($source -notmatch 'const string Version = "([^"]+)"') { throw "No Release.Version in Recorder.cs." }
$version = $Matches[1]

$log = Join-Path $env:TEMP "hollowmere-build.log"
Write-Host "Building $version with $Unity (log: $log)"
$run = Start-Process $Unity -Wait -PassThru -ArgumentList "-batchmode", "-quit", "-projectPath", "`"$project`"",
  "-executeMethod", "Hollowmere.EditorTools.ProjectSetup.BuildWindows", "-logFile", "`"$log`""
if ($run.ExitCode -ne 0 -or -not (Select-String -Path $log -Pattern "Build Finished, Result: Success" -Quiet)) {
  throw "The build failed, so unity\Play was left alone. See $log"
}
if (-not (Test-Path "$build\Banners of Hollowmere.exe")) { throw "The build made no .exe in $build" }

# Mirror the build, but never touch or publish recorded games. Debug folders stay out.
$skip = @("$build\replay", "$play\replay") +
  @(Get-ChildItem $build -Directory | Where-Object { $_.Name -match '(DoNotShip|DontShip)$' } | ForEach-Object { $_.FullName })
robocopy $build $play /MIR /XD $skip /XF version.txt /NJH /NJS /NFL /NDL /NP | Out-Null
if ($LASTEXITCODE -ge 8) { throw "Copying to unity\Play failed (robocopy $LASTEXITCODE)." }
[IO.File]::WriteAllText("$play\version.txt", "$version`n")

$big = Get-ChildItem $play -Recurse -File | Where-Object { $_.FullName -notlike "$play\replay\*" -and $_.Length -gt 95MB }
if ($big) { throw "GitHub refuses files over 100 MB: $($big.Name -join ', ')" }
Write-Host "unity\Play now holds $version."
exit 0
