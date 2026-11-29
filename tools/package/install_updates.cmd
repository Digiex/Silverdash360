@echo off
rem Installs the latest Silverdash360 release from GitHub over this base package.
rem Windows 10 or later. Run it from the folder it came in, beside the Silverdash360 folder.
rem The PowerShell script after the #PS# line below does the work.
powershell -NoProfile -ExecutionPolicy Bypass -Command "$script = (Get-Content -LiteralPath '%~f0' -Raw -Encoding UTF8) -split ('#' + 'PS#\r?\n'), 2; $env:SD360_HERE = '%~dp0'; Invoke-Expression $script[1]"
set result=%errorlevel%
echo.
pause
exit /b %result%
#PS#
$ErrorActionPreference = 'Stop'
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
$here = $env:SD360_HERE.TrimEnd('\')

# The package: the Silverdash360 folder beside this script, or this script's own folder.
$folder = if (Test-Path -LiteralPath (Join-Path $here 'default.xex')) { $here } else { Join-Path $here 'Silverdash360' }
if (-not (Test-Path -LiteralPath (Join-Path $folder 'default.xex'))) {
    Write-Host "No Silverdash360 package here: put this script beside the Silverdash360 folder (with its default.xex)."
    exit 1
}
Write-Host "Silverdash360 package: $folder"

try {
    # The latest release and its zip of Silverdash360's own files.
    $headers = @{ 'User-Agent' = 'Silverdash360-install-updates'; 'Accept' = 'application/vnd.github+json' }
    $release = Invoke-RestMethod -Uri 'https://api.github.com/repos/Digiex/Silverdash360/releases/latest' -Headers $headers
    $asset = $release.assets | Where-Object { $_.name -match '^Silverdash360-[0-9.]+\.zip$' } | Select-Object -First 1
    if (-not $asset) {
        throw "$($release.tag_name) has no Silverdash360 zip."
    }
    Write-Host "Latest release: $($release.name)"

    $work = Join-Path ([IO.Path]::GetTempPath()) ('silverdash360-update-' + [Guid]::NewGuid().ToString('N'))
    New-Item -ItemType Directory -Path $work | Out-Null
    try {
        $zip = Join-Path $work $asset.name
        Write-Host "Downloading $($asset.name) ($([math]::Round($asset.size / 1MB, 1)) MB)..."
        $progress = $ProgressPreference
        $ProgressPreference = 'SilentlyContinue'
        Invoke-WebRequest -Uri $asset.browser_download_url -OutFile $zip -Headers @{ 'User-Agent' = 'Silverdash360-install-updates' } -UseBasicParsing
        $ProgressPreference = $progress

        # Checked against the SHA-256 GitHub gives, as the dashboard's own update does.
        $hash = (Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash.ToLowerInvariant()
        if ($asset.digest -and $asset.digest -like 'sha256:*') {
            if ($hash -ne $asset.digest.Substring(7).ToLowerInvariant()) {
                throw "The download doesn't match the release's SHA-256: try again."
            }
        }
        elseif ((Get-Item -LiteralPath $zip).Length -ne $asset.size) {
            throw "The download is cut short: try again."
        }

        $files = Join-Path $work 'files'
        Expand-Archive -LiteralPath $zip -DestinationPath $files
        $source = if (Test-Path -LiteralPath (Join-Path $files 'Silverdash360.dll')) { $files } else { Join-Path $files 'Silverdash360' }

        # The native images only fit the runtime they were made against
        # (NativeImage.txt); over another, the dashboard runs without them.
        $imagesFit = $true
        $record = Join-Path $source 'NativeImage.txt'
        if (Test-Path -LiteralPath $record) {
            foreach ($line in Get-Content -LiteralPath $record) {
                $entry = $line.Trim()
                if (-not $entry -or $entry.StartsWith('#')) { continue }
                $space = $entry.LastIndexOf(' ')
                $name = $entry.Substring(0, $space)
                $size = [long]$entry.Substring($space + 1)
                $file = Join-Path $folder $name
                if (-not (Test-Path -LiteralPath $file) -or (Get-Item -LiteralPath $file).Length -ne $size) {
                    $imagesFit = $false
                    Write-Host "This package's runtime isn't the one the native images were made for ($name): Silverdash360 will run without them."
                    break
                }
            }
        }
        else {
            $imagesFit = $false
        }

        $copied = 0
        foreach ($item in Get-ChildItem -LiteralPath $source -Recurse -File) {
            $relative = $item.FullName.Substring($source.Length + 1)
            if ($relative -in @('INSTALL.txt', 'NativeImage.txt')) { continue }
            if ($relative -like '*.ni.dll' -and -not $imagesFit) { continue }
            $target = Join-Path $folder $relative
            New-Item -ItemType Directory -Force -Path (Split-Path -Parent $target) | Out-Null
            Copy-Item -LiteralPath $item.FullName -Destination $target -Force
            $copied++
            # An image left beside a newer assembly stops the runtime as it starts.
            if (-not $imagesFit -and $relative -like '*.dll') {
                $image = [IO.Path]::ChangeExtension($target, '.ni.dll')
                if (Test-Path -LiteralPath $image) { Remove-Item -LiteralPath $image -Force }
            }
        }

        # Files a release replaced under another name.
        if ((Test-Path -LiteralPath (Join-Path $folder 'https360.dll')) -and (Test-Path -LiteralPath (Join-Path $folder 'https360.xex'))) {
            Remove-Item -LiteralPath (Join-Path $folder 'https360.xex') -Force
        }

        Write-Host "Installed $($release.tag_name): $copied files into $folder"
        Write-Host 'Copy the Silverdash360 folder to the console as before, over the old one.'
    }
    finally {
        Remove-Item -LiteralPath $work -Recurse -Force -ErrorAction SilentlyContinue
    }
}
catch {
    Write-Host "The update wasn't installed: $($_.Exception.Message)"
    exit 1
}
