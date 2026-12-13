<#
.SYNOPSIS
Builds Silverdash360 for the Xbox 360 and writes the zips a GitHub release carries.

.DESCRIPTION
Builds src\Silverdash360.Avalonia ahead of time with the ADK's tools\Build-XboxApp.ps1 -Aot (with -SkipBuild, takes
the package already in bin\Release\xbox), then writes to -Out (dist\ by default), each with a .sha256 file beside it:

  Silverdash360-Xbox360-<Version>.zip  the package, rooted at the zip's root: what the dashboard's updater and the
                                       AutoUpdate build take (UpdateService.ZipPrefix).
  Silverdash360-<Version>.zip          the same files and a NativeImage.txt of comments only, for the Silverlight
                                       base package's install_updates.cmd and install_updates.command, which take
                                       only a zip of this name and copy the .ni.dll images only when NativeImage.txt
                                       is there and none of its lines names a runtime file that differs.

Attach both to the release, with AutoUpdate.zip (the autoupdate branch's build, the same in every release). The
names inside the zips use /, which every unzip reads (Windows PowerShell's Compress-Archive writes \, which the
Silverlight builds' updater can't read).

.EXAMPLE
.\tools\Release-Xbox360.ps1 -Version 1.0.0
#>
param(
    # Digits and dots only: the base package's scripts take only Silverdash360-<digits and dots>.zip.
    [ValidatePattern('^[0-9]+(\.[0-9]+)*$')][string]$Version,
    [string]$Out,
    # Take the package already built in bin\Release\xbox.
    [switch]$SkipBuild
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root 'src\Silverdash360.Avalonia\Silverdash360.Avalonia.csproj'
$package = Join-Path $root 'src\Silverdash360.Avalonia\bin\Release\xbox'
if (-not $Out) { $Out = Join-Path $root 'dist' }
if (-not $Version) {
    $match = Select-String -Path $project -Pattern '<Silverdash360Version [^>]*>([^<]+)<' | Select-Object -First 1
    if (-not $match) { throw "no Silverdash360Version in ${project}: give -Version" }
    $Version = $match.Matches[0].Groups[1].Value
    if ($Version -notmatch '^[0-9]+(\.[0-9]+)*$') { throw "the project's version ($Version) isn't digits and dots: give -Version" }
}

if (-not $SkipBuild) {
    # The ADK: the ADK360 environment variable, else a clone beside this repo (as the project finds it).
    $adk = if ($env:ADK360) { $env:ADK360 } else { Join-Path (Split-Path -Parent $root) 'Xbox360ADK' }
    # MSBuild takes an environment variable as a property: the version goes into BuildInfo.Version.
    $before = $env:Silverdash360Version
    $env:Silverdash360Version = $Version
    try { & (Join-Path $adk 'tools\Build-XboxApp.ps1') -Project $project -Aot }
    finally { $env:Silverdash360Version = $before }
}
foreach ($required in 'default.xex', 'Silverdash360.dll', 'files.txt') {
    if (-not (Test-Path -LiteralPath (Join-Path $package $required))) { throw "the package in $package has no $required" }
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

foreach ($file in $zip, $legacyZip) {
    "$((Get-FileHash $file -Algorithm SHA256).Hash.ToLower())  $(Split-Path -Leaf $file)" |
        Set-Content "$file.sha256" -Encoding ascii -NoNewline
    Write-Host "$file ($([math]::Round((Get-Item $file).Length / 1MB, 1)) MB)"
}
