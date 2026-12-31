<#
.SYNOPSIS
Runs the update test a release must pass before it's published: the last release updates itself to the new version,
and the new version updates itself to a later one.

.DESCRIPTION
For each platform, takes three zips and has tests\release_update.py try them, each installed by the version before it
through that version's own updater:

  the last release's   Silverdash360-<Platform>-<last>.zip in -From (dist\ by default), where <last> is the highest
                       v* tag below -Version. Not there, it's downloaded from the release on GitHub (gh).
  the one going out    Silverdash360-<Platform>-<Version>.zip in -Dist, as tools\Release-Xbox360.ps1 and
                       tools\Release-Windows.ps1 wrote it: the very file that will be attached to the release.
  a later one          the same commit built again as -NextVersion (999.0.0), by the same scripts with -Trial, into a
                       temporary folder. The build folders (bin\Release\xbox, bin\Release\windows) are left holding
                       that version. -Next names a folder that has these zips already, and nothing is built.

The Windows zip is tried on this PC, with no window. The Xbox 360 zip is tried on a console: -Console is the address
of one with a dashboard running and its debug server on, and -Folder a folder there for the test's copy (new, or one
an earlier run of the test made). The dashboard that was running is started again afterwards.

When both updates of a zip pass, its name and SHA-256 go into Silverdash360-<Version>-update-test.json in -Dist.
tools\Publish-Release.ps1 publishes nothing without that for both zips. A failure takes the zip's result out of the
file and ends with an error.

.EXAMPLE
.\tools\Test-ReleaseUpdate.ps1 -Console 192.168.1.20

.EXAMPLE
.\tools\Test-ReleaseUpdate.ps1 -Platform Windows
#>
param(
    [ValidatePattern('^[0-9]+(\.[0-9]+)*$')][string]$Version,
    [ValidateSet('Xbox360', 'Windows')][string[]]$Platform = @('Xbox360', 'Windows'),
    # The console, host or host:port of its dashboard's debug server: needed for the Xbox 360 zip.
    [string]$Console,
    # On the console, the folder for the test's copy.
    [string]$Folder = '/Hdd1/Apps/Silverdash360-UpdateTest',
    [string]$Dist,
    # Where the last release's zips are (default: -Dist).
    [string]$From,
    [ValidatePattern('^[0-9]+(\.[0-9]+)*$')][string]$NextVersion = '999.0.0',
    # A folder with the later version's zips, built already.
    [string]$Next,
    # The port this PC's stand-in for GitHub listens on, for a firewall that lets the console reach only some (any free one by default).
    [int]$ServerPort,
    [string]$Repository = 'Digiex/Silverdash360',
    # A checkout of Silverdash360-Updater: the Xbox 360 zip's first update goes through its plugin, as it does for
    # the users of a last release that can't update itself on a console (1.1.0).
    [string]$ViaPlugin
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root 'src\Silverdash360\Silverdash360.csproj'
if (-not $Dist) { $Dist = Join-Path $root 'dist' }
if (-not $From) { $From = $Dist }
if (-not $Version) {
    $match = Select-String -Path $project -Pattern '<Silverdash360Version [^>]*>([^<]+)<' | Select-Object -First 1
    if (-not $match) { throw "no Silverdash360Version in ${project}: give -Version" }
    $Version = $match.Matches[0].Groups[1].Value
}
if ($Platform -contains 'Xbox360' -and -not $Console) {
    throw 'the Xbox 360 zip is tried on a console: give -Console (or -Platform Windows for that zip alone; a release needs both)'
}
function ConvertTo-Version([string]$text) {
    $parts = @($text.Split('.')) + '0', '0', '0', '0'
    [Version]($parts[0..3] -join '.')
}
if ((ConvertTo-Version $NextVersion) -le (ConvertTo-Version $Version)) { throw "-NextVersion $NextVersion isn't above $Version" }

# The release before this one: the highest tag below the version.
$last = & git -C $root tag --list 'v*' | Where-Object { $_ -match '^v[0-9]+(\.[0-9]+){0,3}$' } |
    Where-Object { (ConvertTo-Version $_.Substring(1)) -lt (ConvertTo-Version $Version) } |
    Sort-Object { ConvertTo-Version $_.Substring(1) } | Select-Object -Last 1
if (-not $last) { throw "no release tag below $Version to update from" }
$lastVersion = $last.Substring(1)
$commit = & git -C $root rev-parse HEAD

# The version and commit a zip's build has (the DLL's InformationalVersion).
Add-Type -AssemblyName System.IO.Compression.FileSystem
function Get-BuiltAs([string]$zip) {
    $folder = Join-Path ([IO.Path]::GetTempPath()) ([IO.Path]::GetRandomFileName())
    New-Item -ItemType Directory $folder | Out-Null
    try {
        $archive = [IO.Compression.ZipFile]::OpenRead($zip)
        try {
            $entry = $archive.Entries | Where-Object { $_.FullName -eq 'Silverdash360.dll' } | Select-Object -First 1
            if (-not $entry) { throw "$zip has no Silverdash360.dll at its root" }
            $dll = Join-Path $folder 'Silverdash360.dll'
            [IO.Compression.ZipFileExtensions]::ExtractToFile($entry, $dll)
        } finally { $archive.Dispose() }
        (Get-Item -LiteralPath $dll).VersionInfo.ProductVersion
    } finally { Remove-Item -Recurse -Force -LiteralPath $folder }
}

$built = $null
if (-not $Next) {
    $built = Join-Path ([IO.Path]::GetTempPath()) "silverdash-next-$NextVersion-$([IO.Path]::GetRandomFileName())"
    $Next = $built
}
$failed = @()
try {
    foreach ($name in $Platform) {
        $new = Join-Path $Dist "Silverdash360-$name-$Version.zip"
        if (-not (Test-Path -LiteralPath $new)) { throw "there's no ${new}: build it first (tools\Release-$name.ps1)" }
        $as = Get-BuiltAs $new
        if ($as -ne "$Version+$commit") { throw "$new was built as $as, not $Version+${commit}: the later version wouldn't be the same commit's" }

        $old = Join-Path $From "Silverdash360-$name-$lastVersion.zip"
        if (-not (Test-Path -LiteralPath $old)) {
            Write-Host "$old isn't there: downloading it from $last on GitHub"
            New-Item -ItemType Directory -Force $From | Out-Null
            & gh release download $last --repo $Repository --pattern (Split-Path -Leaf $old) --dir $From
            if ($LASTEXITCODE -or -not (Test-Path -LiteralPath $old)) { throw "$last has no $(Split-Path -Leaf $old) to update from" }
        }
        # It is the file that was released: by the release's own record of it on GitHub, else by the .sha256 beside it.
        $oldHash = (Get-FileHash -LiteralPath $old -Algorithm SHA256).Hash.ToLower()
        $released = $null
        $listing = & gh release view $last --repo $Repository --json assets 2>$null
        if (-not $LASTEXITCODE -and $listing) {
            $asset = ($listing | ConvertFrom-Json).assets | Where-Object { $_.name -eq (Split-Path -Leaf $old) } | Select-Object -First 1
            if ($asset -and $asset.digest -like 'sha256:*') { $released = $asset.digest.Substring(7).ToLower() }
        }
        if (-not $released -and (Test-Path -LiteralPath "$old.sha256")) {
            $released = ((Get-Content -LiteralPath "$old.sha256" -Raw) -split '\s+')[0].ToLower()
        }
        if (-not $released) { throw "can't tell whether $old is the file $last released: GitHub didn't answer (gh) and there's no $old.sha256" }
        if ($released -ne $oldHash) { throw "$old isn't the file $last released: its SHA-256 is $oldHash, not $released" }

        $later = Join-Path $Next "Silverdash360-$name-$NextVersion.zip"
        if (-not (Test-Path -LiteralPath $later)) {
            if (-not $built) { throw "there's no $later" }
            Write-Host "Building $NextVersion for $name, the version after $Version"
            & (Join-Path $PSScriptRoot "Release-$name.ps1") -Version $NextVersion -Trial -Out $built 3>$null | Out-Host
            if (-not (Test-Path -LiteralPath $later)) { throw "the build of $NextVersion wrote no $later" }
        }

        $arguments = @((Join-Path $root 'tests\release_update.py'), '--from', $old, '--to', $new, '--next', $later,
                       '--proof', (Join-Path $Dist "Silverdash360-$Version-update-test.json"))
        if ($name -eq 'Xbox360') { $arguments += '--console', $Console, '--folder', $Folder }
        if ($name -eq 'Xbox360' -and $ViaPlugin) { $arguments += '--via-plugin', (Resolve-Path $ViaPlugin).Path }
        if ($ServerPort) { $arguments += '--server-port', $ServerPort }
        & python @arguments | Out-Host
        if ($LASTEXITCODE) { $failed += $name }
    }
} finally {
    if ($built -and (Test-Path -LiteralPath $built)) { Remove-Item -Recurse -Force -LiteralPath $built }
}
if ($failed) { throw "the update test failed for $($failed -join ' and '): $Version can't be published" }
Write-Host "The update test passed for $($Platform -join ' and '): $(Join-Path $Dist "Silverdash360-$Version-update-test.json")"
