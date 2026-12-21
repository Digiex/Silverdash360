<#
.SYNOPSIS
Builds Silverdash360 for the Xbox 360 and writes the zips a GitHub release carries.

.DESCRIPTION
Builds src\Silverdash360 ahead of time with the ADK's tools\Build-XboxApp.ps1 -Aot (with -SkipBuild, takes
the package already in bin\Release\xbox), then writes to -Out (dist\ by default), each with a .sha256 file beside it:

  Silverdash360-Xbox360-<Version>.zip  the package, rooted at the zip's root: what the dashboard's updater and the
                                       AutoUpdate build take (UpdateService.ZipPrefix).
  Silverdash360-<Version>.zip          the same files and a NativeImage.txt of comments only, for the Silverlight
                                       base package's install_updates.cmd and install_updates.command, which take
                                       only a zip of this name and copy the .ni.dll images only when NativeImage.txt
                                       is there and none of its lines names a runtime file that differs.

  AutoUpdate.zip                       the silverlight-autoupdate branch's build (-AutoUpdate), the same in every release.
  release-notes.md                     what to fill in for the release's notes, unless it's there already.
  Silverdash360-<Version>-build.txt    the commits and the runtime it was built from: for us, not for the release.

Attach the three zips to the release, AutoUpdate.zip first. It publishes nothing. It stops when something isn't fit to
hand out: uncommitted changes, a version that isn't above the last release's, a package built from another commit or
version, missing native images, a file made for testing, or names the updaters can't take. -Trial says those as
warnings instead, for zips that stay here. The names inside the zips use /, which every unzip reads (Windows
PowerShell's Compress-Archive writes \, which the Silverlight builds' updater can't read).

.EXAMPLE
.\tools\Release-Xbox360.ps1 -Version 1.0.0 -AutoUpdate ..\sd-silverlight\AutoUpdate.zip

.EXAMPLE
.\tools\Release-Xbox360.ps1 -SkipBuild -Trial -Out C:\Temp\trial
#>
param(
    # Digits and dots only: the base package's scripts take only Silverdash360-<digits and dots>.zip.
    [ValidatePattern('^[0-9]+(\.[0-9]+)*$')][string]$Version,
    [string]$Out,
    # Take the package already built in bin\Release\xbox.
    [switch]$SkipBuild,
    # The silverlight-autoupdate branch's zip (AUTOUPDATE.md there), copied to -Out as AutoUpdate.zip.
    [string]$AutoUpdate,
    # Zips to try, not to hand out: what's wrong is a warning.
    [switch]$Trial
)
$ErrorActionPreference = 'Stop'
function Stop-Release([string]$why) {
    if ($Trial) { Write-Warning $why } else { throw "$why (-Trial makes the zips all the same)" }
}
$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root 'src\Silverdash360\Silverdash360.csproj'
$package = Join-Path $root 'src\Silverdash360\bin\Release\xbox'
if (-not $Out) { $Out = Join-Path $root 'dist' }
if (-not $Version) {
    $match = Select-String -Path $project -Pattern '<Silverdash360Version [^>]*>([^<]+)<' | Select-Object -First 1
    if (-not $match) { throw "no Silverdash360Version in ${project}: give -Version" }
    $Version = $match.Matches[0].Groups[1].Value
    if ($Version -notmatch '^[0-9]+(\.[0-9]+)*$') { throw "the project's version ($Version) isn't digits and dots: give -Version" }
}

# The commit: clean, so the tag is what was built, and the version above every release's.
$commit = & git -C $root rev-parse HEAD
if ($LASTEXITCODE) { throw "$root isn't a git checkout" }
$changes = @(& git -C $root status --porcelain)
if ($changes) { Stop-Release "there are $($changes.Count) changes that aren't committed, such as $($changes[0].Trim())" }
# 1.0 and 1.0.0 are one version, and [Version] needs two parts at least.
function ConvertTo-Version([string]$text) {
    $parts = @($text.Split('.')) + '0', '0', '0', '0'
    [Version]($parts[0..3] -join '.')
}
$last = & git -C $root tag --list 'v*' | Where-Object { $_ -match '^v[0-9]+(\.[0-9]+){0,3}$' } |
    Sort-Object { ConvertTo-Version $_.Substring(1) } | Select-Object -Last 1
if ($last -and (ConvertTo-Version $Version) -le (ConvertTo-Version $last.Substring(1))) {
    Stop-Release "version $Version isn't above the last release, $last"
}

# The ADK: the ADK360 environment variable, else a clone beside this repo (as the project finds it).
$adk = if ($env:ADK360) { $env:ADK360 } else { Join-Path (Split-Path -Parent $root) 'Xbox360ADK' }
if (-not $SkipBuild) {
    # MSBuild takes an environment variable as a property: the version goes into BuildInfo.Version.
    $before = $env:Silverdash360Version
    $env:Silverdash360Version = $Version
    try { & (Join-Path $adk 'tools\Build-XboxApp.ps1') -Project $project -Aot }
    finally { $env:Silverdash360Version = $before }
}
foreach ($required in 'default.xex', 'Silverdash360.dll', 'files.txt') {
    if (-not (Test-Path -LiteralPath (Join-Path $package $required))) { throw "the package in $package has no $required" }
}

# The package is this commit's and version's: the DLL has both (InformationalVersion).
$built = (Get-Item -LiteralPath (Join-Path $package 'Silverdash360.dll')).VersionInfo.ProductVersion
if ($built -ne "$Version+$commit") { Stop-Release "the package's Silverdash360.dll is $built, not $Version+$commit" }
# Its native images: without them the dashboard takes 18 seconds to start instead of 5.
foreach ($list in 'ni.txt', 'aot.txt') {
    if (-not (Test-Path -LiteralPath (Join-Path $package $list))) { Stop-Release "the package has no ${list}: build it with -Aot" }
}
if (Test-Path -LiteralPath (Join-Path $package 'ni.txt')) {
    $images = @(Get-Content -LiteralPath (Join-Path $package 'ni.txt') | ForEach-Object { ($_ -split ' ')[0] } |
        Where-Object { $_ -like '*.ni.dll' })
    if ($images -notcontains 'Silverdash360.ni.dll') { Stop-Release 'ni.txt has no image of Silverdash360.dll' }
    foreach ($image in $images) {
        if (-not (Test-Path -LiteralPath (Join-Path $package $image))) { Stop-Release "ni.txt names $image, which isn't there" }
    }
}
# Licenses go with every copy (THIRD-PARTY-NOTICES.md).
foreach ($text in 'LICENSE.md', 'THIRD-PARTY-NOTICES.md', 'licenses\dotnet-runtime.txt') {
    if (-not (Test-Path -LiteralPath (Join-Path $package $text))) { Stop-Release "the package has no $text" }
}
# Nothing made for testing or by a run: debug-server turns on a server with no password.
foreach ($left in 'debug-server', 'native-check', 'plugins-off', 'shell-hub', 'Data', 'bak', '_release', 'default.log') {
    if (Test-Path -LiteralPath (Join-Path $package $left)) { Stop-Release "the package has ${left}, from a test" }
}
# Names the updaters can take: the drive's 42 characters less the .new and .old the Silverlight one adds, and ASCII.
foreach ($name in Get-ChildItem -LiteralPath $package -Recurse -Force -Name) {
    $leaf = Split-Path -Leaf $name
    if ($leaf.Length -gt 38) { Stop-Release "$name is $($leaf.Length) characters long: 38 at most" }
    if ($name -match '[^\x20-\x7e]') { Stop-Release "$name isn't plain ASCII" }
}

New-Item -ItemType Directory -Force $Out | Out-Null
$zip = Join-Path $Out "Silverdash360-Xbox360-$Version.zip"
$legacyZip = Join-Path $Out "Silverdash360-$Version.zip"
Remove-Item -Force -ErrorAction SilentlyContinue $zip, $legacyZip, "$zip.sha256", "$legacyZip.sha256"

# Every top-level file and folder of the package, so the names inside start at the zip's root.
$items = @(Get-ChildItem -LiteralPath $package -Force -Name)
$tar = Join-Path $env:SystemRoot 'System32\tar.exe'
& $tar -a -c -f $zip -C $package @items
if ($LASTEXITCODE) { throw 'zipping the package failed' }

# The base package's scripts: with no NativeImage.txt they skip every .ni.dll and delete those beside the files they
# copy, so the dashboard would start without its images. Comment lines name no runtime file, so the images are copied.
$extra = Join-Path ([IO.Path]::GetTempPath()) ('sd360-release-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory $extra | Out-Null
try {
    "# Silverdash360 $Version brings its own runtime: its images fit it, whatever runtime the folder had.`r`n" |
        Set-Content -LiteralPath (Join-Path $extra 'NativeImage.txt') -Encoding ascii -NoNewline
    & $tar -a -c -f $legacyZip -C $package @items -C $extra NativeImage.txt
    if ($LASTEXITCODE) { throw 'zipping the base package update failed' }
}
finally { Remove-Item -Recurse -Force -ErrorAction SilentlyContinue $extra }

$assets = @($zip, $legacyZip)
if ($AutoUpdate) {
    $bridge = Join-Path $Out 'AutoUpdate.zip'
    if ((Resolve-Path -LiteralPath $AutoUpdate).Path -ne $bridge) { Copy-Item -LiteralPath $AutoUpdate $bridge -Force }
    $assets += $bridge
} else {
    Stop-Release 'no AutoUpdate.zip: consoles on 0.5.0 and older need it in every release (-AutoUpdate)'
}
# What the updaters read: names with /, and the Silverlight one finds Silverdash360.dll at the zip's root.
Add-Type -AssemblyName System.IO.Compression.FileSystem
foreach ($file in $assets) {
    $archive = [IO.Compression.ZipFile]::OpenRead($file)
    try { $names = @($archive.Entries | ForEach-Object { $_.FullName }) } finally { $archive.Dispose() }
    if ($names -match '\\') { throw "$file has names with \, which the Silverlight updater can't read" }
    if ($names -notcontains 'Silverdash360.dll') { throw "$file has no Silverdash360.dll at its root" }
}

# What it was built from, to build it again.
$profile360 = Join-Path $adk 'runtime\xenon\profile.json'
@(
    "Silverdash360 $Version, commit $commit"
    "Xbox360ADK commit $(& git -C $adk rev-parse HEAD)$(if (& git -C $adk status --porcelain --untracked-files=no) { ', with changes' })"
    "Package: $built"
    'Runtime profile:'
    if (Test-Path -LiteralPath $profile360) { Get-Content -LiteralPath $profile360 -Raw } else { '(from the Adk360 packages)' }
) | Set-Content (Join-Path $Out "Silverdash360-$Version-build.txt") -Encoding utf8

# The notes, to fill in. 0.5.0's update screen shows their first 12 lines as plain text, so the move comes first.
$notes = Join-Path $Out 'release-notes.md'
if (-not (Test-Path -LiteralPath $notes)) {
    @'
Silverdash360 now runs on its own .NET 10 runtime instead of Silverlight.
Updating from 0.5.0 or older takes two steps, both by itself: a small update first, then the new version.
Leave the console on until the new version has started. It takes about two minutes.
If it closes on the way, start Silverdash360 again and it goes on.
Your settings, library and themes stay. The old version is kept in the "bak" folder.

## New

-

## Fixed

-

## Installing

New install, or updating by hand: `Silverdash360-Xbox360-{0}.zip`, the whole dashboard. Leave the other zips alone: `AutoUpdate.zip` is for the updater of 0.5.0 and older, and `Silverdash360-{0}.zip` for the old base package's update scripts.
'@.Replace('{0}', $Version) | Set-Content $notes -Encoding utf8
    Write-Host "$notes to fill in"
}

foreach ($file in $assets) {
    "$((Get-FileHash $file -Algorithm SHA256).Hash.ToLower())  $(Split-Path -Leaf $file)" |
        Set-Content "$file.sha256" -Encoding ascii -NoNewline
    Write-Host "$file ($([math]::Round((Get-Item $file).Length / 1MB, 1)) MB)"
}
