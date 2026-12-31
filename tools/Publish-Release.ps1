<#
.SYNOPSIS
Publishes a release of Silverdash360 on GitHub, once its zips have passed the update test.

.DESCRIPTION
Takes what tools\Release-Xbox360.ps1 and tools\Release-Windows.ps1 wrote to -Dist (dist\ by default) and makes the
GitHub release v<Version> with it (gh release create): AutoUpdate.zip, Silverdash360-<Version>.zip,
Silverdash360-Xbox360-<Version>.zip and Silverdash360-Windows-<Version>.zip, each with its .sha256 file, and
release-notes.md as the notes. As a pre-release unless -Latest says otherwise, so that it can be tried from GitHub's
own files before every dashboard is offered it.

It publishes nothing unless tools\Test-ReleaseUpdate.ps1 passed for these very files. For the Xbox 360 zip and the
Windows zip, Silverdash360-<Version>-update-test.json must say that:

  - the zip with this SHA-256 was installed by the last release (the highest v* tag below the version), through that
    release's own updater, and started (on a console, from a release that can't update itself there, 1.1.0, through
    the store's updater plugin, as its users do: Test-ReleaseUpdate.ps1 -ViaPlugin; the result says "through");
  - that install then updated itself to a later version, and started;
  - the Xbox 360 zip's test ran on a console.

A zip built again after its test has another SHA-256, and needs its test again. It also stops when a file is missing
or isn't what its .sha256 says, when the two console zips differ, or when the tag v<Version> isn't the commit the zips
were built from. There is no switch that leaves the update test out.

-Check does everything but publish.

.EXAMPLE
.\tools\Publish-Release.ps1 -Check

.EXAMPLE
.\tools\Publish-Release.ps1
#>
param(
    [ValidatePattern('^[0-9]+(\.[0-9]+)*$')][string]$Version,
    [string]$Dist,
    # Only check: nothing is published.
    [switch]$Check,
    # A draft, which only people with access to the repository see.
    [switch]$Draft,
    # The latest release at once, not a pre-release.
    [switch]$Latest,
    [string]$Repository = 'Digiex/Silverdash360'
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root 'src\Silverdash360\Silverdash360.csproj'
if (-not $Dist) { $Dist = Join-Path $root 'dist' }
if (-not $Version) {
    $match = Select-String -Path $project -Pattern '<Silverdash360Version [^>]*>([^<]+)<' | Select-Object -First 1
    if (-not $match) { throw "no Silverdash360Version in ${project}: give -Version" }
    $Version = $match.Matches[0].Groups[1].Value
}
function ConvertTo-Version([string]$text) {
    $parts = @($text.Split('.')) + '0', '0', '0', '0'
    [Version]($parts[0..3] -join '.')
}
function Get-Sha256([string]$path) { (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash.ToLower() }

# The files, each what its .sha256 says.
$console = Join-Path $Dist "Silverdash360-Xbox360-$Version.zip"
$legacy = Join-Path $Dist "Silverdash360-$Version.zip"
$windows = Join-Path $Dist "Silverdash360-Windows-$Version.zip"
$zips = @((Join-Path $Dist 'AutoUpdate.zip'), $legacy, $console, $windows)
$notes = Join-Path $Dist 'release-notes.md'
foreach ($file in $zips + $notes) {
    if (-not (Test-Path -LiteralPath $file -PathType Leaf)) { throw "there's no $file" }
}
foreach ($zip in $zips) {
    if (-not (Test-Path -LiteralPath "$zip.sha256")) { throw "there's no $zip.sha256" }
    $said = ((Get-Content -LiteralPath "$zip.sha256" -Raw) -split '\s+')[0].ToLower()
    if ($said -ne (Get-Sha256 $zip)) { throw "$zip isn't what $zip.sha256 says: it was changed after it was built" }
}
if ((Get-Sha256 $console) -ne (Get-Sha256 $legacy)) { throw "$legacy isn't the same as $console" }

# The update test: both zips, these very files, from the last release and on to a later version.
$last = & git -C $root tag --list 'v*' | Where-Object { $_ -match '^v[0-9]+(\.[0-9]+){0,3}$' } |
    Where-Object { (ConvertTo-Version $_.Substring(1)) -lt (ConvertTo-Version $Version) } |
    Sort-Object { ConvertTo-Version $_.Substring(1) } | Select-Object -Last 1
if (-not $last) { throw "no release tag below $Version" }
$proofPath = Join-Path $Dist "Silverdash360-$Version-update-test.json"
$how = "run tools\Test-ReleaseUpdate.ps1 first"
if (-not (Test-Path -LiteralPath $proofPath)) { throw "the update test hasn't passed for ${Version}: there's no ${proofPath} ($how)" }
$proof = Get-Content -LiteralPath $proofPath -Raw | ConvertFrom-Json
foreach ($zip in $console, $windows) {
    $name = Split-Path -Leaf $zip
    $result = if ($proof.results) { $proof.results.PSObject.Properties[$name] } else { $null }
    if (-not $result) { throw "the update test hasn't passed for ${name} ($how)" }
    $result = $result.Value
    if ($result.sha256 -ne (Get-Sha256 $zip)) { throw "$name was built again after its update test: test this one ($how)" }
    if ($result.version -ne $Version) { throw "${name}'s update test was of version $($result.version)" }
    if ((ConvertTo-Version $result.from.version) -ne (ConvertTo-Version $last.Substring(1))) {
        throw "${name}'s update test started from $($result.from.version), not from the last release, $last ($how)"
    }
    $legs = @($result.legs)
    if ($legs.Count -ne 2 -or $legs[0].from -ne $result.from.version -or $legs[0].to -ne $Version -or
        $legs[1].from -ne $Version -or $legs[1].to -ne $result.next.version -or
        (ConvertTo-Version $result.next.version) -le (ConvertTo-Version $Version)) {
        throw "${name}'s update test doesn't have both updates: $($last.Substring(1)) to $Version, and $Version to a later version ($how)"
    }
    if ($name -like 'Silverdash360-Xbox360-*' -and $result.on -ne 'console') { throw "${name}'s update test didn't run on a console ($how)" }
    $through = if ($legs[0].through) { " (through $($legs[0].through))" } else { '' }
    Write-Host "$name passed the update test: $($legs[0].from) to $($legs[0].to)$through, then to $($legs[1].to), on $($result.on) ($($result.passed))"
}

# The tag is the commit the zips were built from.
Add-Type -AssemblyName System.IO.Compression.FileSystem
$tagged = & git -C $root rev-parse --verify --quiet "refs/tags/v$Version^{commit}"
if (-not $tagged) { throw "there's no tag v${Version}: tag the commit the zips were built from, and push the tag" }
foreach ($zip in $console, $windows) {
    $folder = Join-Path ([IO.Path]::GetTempPath()) ([IO.Path]::GetRandomFileName())
    New-Item -ItemType Directory $folder | Out-Null
    try {
        $archive = [IO.Compression.ZipFile]::OpenRead($zip)
        try {
            $entry = $archive.Entries | Where-Object { $_.FullName -eq 'Silverdash360.dll' } | Select-Object -First 1
            [IO.Compression.ZipFileExtensions]::ExtractToFile($entry, (Join-Path $folder 'Silverdash360.dll'))
        } finally { $archive.Dispose() }
        $as = (Get-Item -LiteralPath (Join-Path $folder 'Silverdash360.dll')).VersionInfo.ProductVersion
    } finally { Remove-Item -Recurse -Force -LiteralPath $folder }
    if ($as -ne "$Version+$tagged") { throw "$zip was built as $as, and the tag v$Version is $tagged" }
}

$assets = @($zips | ForEach-Object { $_; "$_.sha256" })
if ($Check) {
    Write-Host "v$Version can be published: $($assets.Count) files in $Dist"
    return
}
$arguments = @('release', 'create', "v$Version", '--repo', $Repository, '--verify-tag', '--title', "Silverdash360 $Version",
               '--notes-file', $notes)
if ($Draft) { $arguments += '--draft' }
if ($Latest) { $arguments += '--latest' } else { $arguments += '--prerelease' }
& gh @arguments @assets
if ($LASTEXITCODE) { throw 'gh release create failed' }
if (-not $Latest) {
    Write-Host "v$Version is out as a pre-release. Try an update from GitHub's own files, then: gh release edit v$Version --repo $Repository --prerelease=false --latest"
}
