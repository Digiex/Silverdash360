<#
.SYNOPSIS
Builds Silverdash360 for Windows and writes the zip a GitHub release carries for it.

.DESCRIPTION
Publishes src\Silverdash360.Pc for 64-bit Windows with its own .NET runtime (self-contained, so a PC needs nothing
installed first), as a folder of files (not one file: the updater replaces files one by one, and plugins go in a folder
beside the program), into src\Silverdash360.Pc\bin\Release\windows. Then writes to -Out (dist\ by default):

  Silverdash360-Windows-<Version>.zip  the program's folder, rooted at the zip's root, with files.txt naming every file:
                                       what the PC build's updater takes (UpdateService.ZipPrefix). None of the
                                       console's updaters takes it: it doesn't start with Silverdash360-Xbox360-, it
                                       isn't Silverdash360-<digits and dots>.zip, and it sorts after AutoUpdate.zip.

with a .sha256 file beside it. Attach it to the release with tools\Release-Xbox360.ps1's zips, of the same version. It
publishes nothing. It stops when something isn't fit to hand out: uncommitted changes, a version that isn't above the
last release's, a build of another commit or version, or a file left by a test. -Trial says those as warnings instead,
for a zip that stays here (to try an update, say).

.EXAMPLE
.\tools\Release-Windows.ps1 -Version 1.0.0

.EXAMPLE
.\tools\Release-Windows.ps1 -Version 9.9.9 -Trial -Out C:\Temp\trial
#>
param(
    [ValidatePattern('^[0-9]+(\.[0-9]+)*$')][string]$Version,
    [string]$Out,
    # Take the folder already published in bin\Release\windows.
    [switch]$SkipBuild,
    # A zip to try, not to hand out: what's wrong is a warning.
    [switch]$Trial
)
$ErrorActionPreference = 'Stop'
function Stop-Release([string]$why) {
    if ($Trial) { Write-Warning $why } else { throw "$why (-Trial makes the zip all the same)" }
}
$root = Split-Path -Parent $PSScriptRoot
$versionProject = Join-Path $root 'src\Silverdash360\Silverdash360.csproj'
$project = Join-Path $root 'src\Silverdash360.Pc\Silverdash360.Pc.csproj'
$package = Join-Path $root 'src\Silverdash360.Pc\bin\Release\windows'
if (-not $Out) { $Out = Join-Path $root 'dist' }
if (-not $Version) {
    $match = Select-String -Path $versionProject -Pattern '<Silverdash360Version [^>]*>([^<]+)<' | Select-Object -First 1
    if (-not $match) { throw "no Silverdash360Version in ${versionProject}: give -Version" }
    $Version = $match.Matches[0].Groups[1].Value
}

# The commit: clean, so the tag is what was built, and the version above every release's.
$commit = & git -C $root rev-parse HEAD
if ($LASTEXITCODE) { throw "$root isn't a git checkout" }
$changes = @(& git -C $root status --porcelain)
if ($changes) { Stop-Release "there are $($changes.Count) changes that aren't committed, such as $($changes[0].Trim())" }
function ConvertTo-Version([string]$text) {
    $parts = @($text.Split('.')) + '0', '0', '0', '0'
    [Version]($parts[0..3] -join '.')
}
$last = & git -C $root tag --list 'v*' | Where-Object { $_ -match '^v[0-9]+(\.[0-9]+){0,3}$' } |
    Sort-Object { ConvertTo-Version $_.Substring(1) } | Select-Object -Last 1
if ($last -and (ConvertTo-Version $Version) -le (ConvertTo-Version $last.Substring(1))) {
    Stop-Release "version $Version isn't above the last release, $last"
}

if (-not $SkipBuild) {
    if (Test-Path -LiteralPath $package) { Remove-Item -Recurse -Force -LiteralPath $package }
    # MSBuild takes an environment variable as a property: the version goes into BuildInfo.Version.
    $before = $env:Silverdash360Version
    $env:Silverdash360Version = $Version
    try {
        & dotnet publish $project -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false -o $package
        if ($LASTEXITCODE) { throw 'dotnet publish failed' }
    }
    finally { $env:Silverdash360Version = $before }
}
foreach ($required in 'Silverdash360.exe', 'Silverdash360.dll', 'LICENSE.md', 'THIRD-PARTY-NOTICES.md') {
    if (-not (Test-Path -LiteralPath (Join-Path $package $required))) { throw "the build in $package has no $required" }
}
# The build is this commit's and version's: the DLL has both (InformationalVersion).
$built = (Get-Item -LiteralPath (Join-Path $package 'Silverdash360.dll')).VersionInfo.ProductVersion
if ($built -ne "$Version+$commit") { Stop-Release "the build's Silverdash360.dll is $built, not $Version+$commit" }
# Nothing made by a run or a test.
foreach ($left in 'Data', 'Plugins', 'Shells', 'bak', '_release', 'Logs') {
    if (Test-Path -LiteralPath (Join-Path $package $left)) { Stop-Release "the build has ${left}, from a run" }
}
# Every file, a path a line with /: an update moves the DLLs beside the program that it doesn't name into bak.
$listed = @(Get-ChildItem -LiteralPath $package -Recurse -File -Force |
    ForEach-Object { $_.FullName.Substring($package.Length + 1).Replace('\', '/') } | Where-Object { $_ -ne 'files.txt' } |
    Sort-Object)
($listed + 'files.txt') -join "`n" | Set-Content -LiteralPath (Join-Path $package 'files.txt') -Encoding utf8 -NoNewline

New-Item -ItemType Directory -Force $Out | Out-Null
$zip = Join-Path $Out "Silverdash360-Windows-$Version.zip"
Remove-Item -Force -ErrorAction SilentlyContinue $zip, "$zip.sha256"
$items = @(Get-ChildItem -LiteralPath $package -Force -Name)
$tar = Join-Path $env:SystemRoot 'System32\tar.exe'
& $tar -a -c -f $zip -C $package @items
if ($LASTEXITCODE) { throw 'zipping the build failed' }

# What the updater reads: names with /, and the program and its DLL at the zip's root.
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive = [IO.Compression.ZipFile]::OpenRead($zip)
try { $names = @($archive.Entries | ForEach-Object { $_.FullName }) } finally { $archive.Dispose() }
if ($names -match '\\') { throw "$zip has names with \" }
foreach ($required in 'Silverdash360.exe', 'Silverdash360.dll') {
    if ($names -notcontains $required) { throw "$zip has no $required at its root" }
}

"$((Get-FileHash $zip -Algorithm SHA256).Hash.ToLower())  $(Split-Path -Leaf $zip)" |
    Set-Content "$zip.sha256" -Encoding ascii -NoNewline
Write-Host "$zip ($([math]::Round((Get-Item $zip).Length / 1MB, 1)) MB), $($listed.Count) files, built as $built"
if (-not $Trial) { Write-Host 'Next: tools\Test-ReleaseUpdate.ps1, the update test a release must pass before tools\Publish-Release.ps1 publishes it.' }
