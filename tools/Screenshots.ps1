<#
.SYNOPSIS
Takes the docs' screenshots in xenia, in each language, with the test library.
.DESCRIPTION
Starts the Debug build in xenia-edge (tools\Run.ps1 -Install), with the test
library's titles on the shelves (Services\TestLibrary.cs), and for each
language runs tools\docs_screenshots.py, which picks the language in the
dashboard's settings, starts it again in it, and saves the screenshots in
docs\images: home.webp for English, home.es.webp for Spanish and so on, which
the docs' pages in that language show (mkdocs-static-i18n). One xenia does
them all, as an English console in the United States (or, for one language,
a console in it); with -ConsolePerLanguage, each language has a xenia of its
own, as a console set to it and a country that speaks it, so settings show
the language as the console's.

Build first (.\tools\Build.ps1 -Debug). The content folder keeps the art
xenia downloaded, so later runs are quicker. Only one xenia-edge at a time:
close any other first.
.EXAMPLE
.\tools\Screenshots.ps1 -Languages es,pt
.EXAMPLE
.\tools\Screenshots.ps1 -Languages es -Only home games-covers
.EXAMPLE
.\tools\Screenshots.ps1 -Languages en,de,fi -Review
For checking translations: more screens, and the texts cut off on each, side
by side in one page.
#>
param(
    # en, es, pt and their countries' variants (es-es, pt-pt).
    [string[]]$Languages = @('es', 'pt'),
    # The test library's titles of each kind.
    [string]$TestLibrary = '30',
    # Just these screenshots (docs_screenshots.py --only).
    [string[]]$Only = @(),
    [string]$ContentRoot = (Join-Path $env:TEMP 'silverdash-screenshots'),
    # How long to wait for the dashboard to answer after starting xenia.
    [int]$StartSeconds = 120,
    # For checking translations: more screens and the texts cut off on each,
    # into <ContentRoot>\review\<language>, put side by side in
    # <ContentRoot>\review\index.html (tools\review_sheet.py); not into docs\images.
    [switch]$Review,
    # A xenia for each language, as a console in it, in place of one for all.
    [switch]$ConsolePerLanguage
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$python = & (Join-Path $PSScriptRoot 'Config.ps1') Python
if (-not $python) { $python = 'python' }

# A console in each language: its XC_LANGUAGE and a country's XOnline id
# (xenia's --user_language and --user_country), so the dashboard starts in it.
$consoles = @{
    'en'    = @(1, 103)   # English, United States
    'es'    = @(5, 71)    # Spanish, Mexico: Latin America's Spanish
    'es-es' = @(5, 31)    # Spanish, Spain
    'pt'    = @(9, 13)    # Portuguese, Brazil
    'pt-pt' = @(9, 84)    # Portuguese, Portugal
    'de'    = @(3, 24)    # German, Germany
    'fr'    = @(4, 34)    # French, France
    'it'    = @(6, 50)    # Italian, Italy
    'nl'    = @(16, 74)   # Dutch, Netherlands
    'ja'    = @(2, 53)    # Japanese, Japan
    'ko'    = @(7, 56)    # Korean, Korea
    'zh-hant' = @(8, 101) # Traditional Chinese, Taiwan
    'zh-hans' = @(17, 20) # Simplified Chinese, China
    'pl'    = @(11, 82)   # Polish, Poland
    'ru'    = @(12, 88)   # Russian, Russia
    'sv'    = @(13, 90)   # Swedish, Sweden
    'nb'    = @(15, 75)   # Norwegian, Norway
    'tr'    = @(14, 99)   # Turkish, Turkey
    # The console has no menus in these: English, in their country, which picks them.
    'da'    = @(1, 25)    # Denmark
    'fi'    = @(1, 32)    # Finland
    'el'    = @(1, 37)    # Greece
    'hu'    = @(1, 42)    # Hungary
    'sk'    = @(1, 93)    # Slovakia
    'cs'    = @(1, 23)    # Czech Republic
    # Nor has it Ukraine: English, in the United States, and Ukrainian picked
    # in Silverdash360's own language setting (docs_screenshots.py does).
    'uk'    = @(1, 103)   # United States
}

New-Item -ItemType Directory -Force -Path $ContentRoot | Out-Null
foreach ($language in $Languages) {
    if (-not $consoles.ContainsKey($language)) {
        throw "No console settings for ${language}: add its language and country to `$consoles in Screenshots.ps1."
    }
}

# Starts xenia as a console with these settings, until its debug server answers.
function Start-Xenia($console, $name) {
    # The last xenia, still closing.
    for ($wait = 0; $wait -lt 20 -and (Get-Process xenia_edge -ErrorAction SilentlyContinue); $wait++) {
        Start-Sleep -Seconds 1
    }
    if (Get-Process xenia_edge -ErrorAction SilentlyContinue) {
        throw 'xenia-edge is running: close it first (one at a time).'
    }
    $output = Join-Path $ContentRoot "run-$name"
    $job = Start-Job -ScriptBlock {
        param($run, $content, $output, $testLibrary, $console)
        & $run -ContentRoot $content -Install -TestLibrary $testLibrary -Seconds 7200 -Output $output `
            -ExtraArgs @('--systemlink_transport=off', '--unattended', "--user_language=$($console[0])", "--user_country=$($console[1])")
    } -ArgumentList (Join-Path $PSScriptRoot 'Run.ps1'), $ContentRoot, $output, $TestLibrary, $console
    $end = (Get-Date).AddSeconds($StartSeconds)
    $up = $false
    while ((Get-Date) -lt $end -and -not $up) {
        Start-Sleep -Seconds 3
        $client = New-Object Net.Sockets.TcpClient
        try { $client.Connect('127.0.0.1', 4601); $up = $true } catch { } finally { $client.Dispose() }
    }
    if (-not $up) {
        Stop-Xenia $job
        throw "The dashboard didn't answer within $StartSeconds s: see $output."
    }
    return $job
}

function Stop-Xenia($job) {
    Get-Process xenia_edge -ErrorAction SilentlyContinue | Stop-Process -Force
    Stop-Job $job -ErrorAction SilentlyContinue
    Remove-Job $job -Force -ErrorAction SilentlyContinue
}

function Invoke-Screenshots($language) {
    Write-Host "== $language" -ForegroundColor Cyan
    $arguments = @((Join-Path $PSScriptRoot 'docs_screenshots.py'), '127.0.0.1', '--language', $language,
                   '--test-library', $TestLibrary, '--content-root', $ContentRoot)
    if ($Only) { $arguments += @('--only') + $Only }
    if ($Review) { $arguments += @('--review', '--out', (Join-Path $ContentRoot "review\$language")) }
    & $python @arguments
    if ($LASTEXITCODE -ne 0) {
        throw "docs_screenshots.py failed for $language."
    }
}

if ($ConsolePerLanguage) {
    foreach ($language in $Languages) {
        $job = Start-Xenia $consoles[$language] $language
        try { Invoke-Screenshots $language } finally { Stop-Xenia $job }
    }
}
else {
    $console = if ($Languages.Count -eq 1) { $consoles[$Languages[0]] } else { $consoles['en'] }
    $job = Start-Xenia $console 'all'
    try {
        foreach ($language in $Languages) { Invoke-Screenshots $language }
    }
    finally { Stop-Xenia $job }
}
if ($Review) {
    & $python (Join-Path $PSScriptRoot 'review_sheet.py') (Join-Path $ContentRoot 'review')
}
else {
    Write-Host "Screenshots in $(Join-Path $root 'docs\images')"
}
