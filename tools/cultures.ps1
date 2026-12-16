<#
.SYNOPSIS
Writes src\Silverdash360\Core\CultureData.cs: how each of Silverdash360's languages writes numbers, dates and times.

.DESCRIPTION
The console's .NET has no ICU, so it knows no culture but the invariant one. Silverdash360 makes the shown language's
culture itself (Core\Cultures.cs) from this table, which this takes from the PC's .NET. Run it again after adding a
language.

.EXAMPLE
pwsh tools\cultures.ps1
#>
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
# The strings' languages, and the culture each takes its formats from where its code isn't one by itself.
$cultures = [ordered]@{ 'en' = 'en-US'; 'en-gb' = 'en-GB' }
$names = @{ 'zh-hans' = 'zh-CN'; 'zh-hant' = 'zh-TW'; 'pt' = 'pt-BR'; 'es' = 'es-MX'; 'nb' = 'nb-NO' }
Get-ChildItem (Join-Path $root 'src\Silverdash360\Strings\Strings.*.resx') | Sort-Object Name | ForEach-Object {
    $code = $_.BaseName.Substring('Strings.'.Length)
    if (-not $cultures.Contains($code)) { $cultures[$code] = $names[$code] ?? $code }
}
$quote = { param($text) '"' + $text.Replace('\', '\\').Replace('"', '\"') + '"' }
$lines = foreach ($code in $cultures.Keys) {
    $culture = [Globalization.CultureInfo]::CreateSpecificCulture($cultures[$code])
    $number = $culture.NumberFormat
    $date = $culture.DateTimeFormat
    # A 12-hour clock for a console set to one, where the language's own has 24 hours.
    $time12 = if ($date.ShortTimePattern -match 't') { $date.ShortTimePattern } else { $date.ShortTimePattern -replace 'H+', 'h' -replace '$', ' tt' }
    $fields = @(
        $code, $number.NumberDecimalSeparator, $number.NumberGroupSeparator, $date.ShortTimePattern, $time12,
        $date.AMDesignator, $date.PMDesignator, $date.ShortDatePattern, $date.LongDatePattern, $date.DateSeparator, $date.TimeSeparator,
        ($date.MonthNames[0..11] -join '|'), ($date.AbbreviatedMonthNames[0..11] -join '|'),
        ($date.MonthGenitiveNames[0..11] -join '|'), ($date.AbbreviatedMonthGenitiveNames[0..11] -join '|'),
        ($date.DayNames -join '|'), ($date.AbbreviatedDayNames -join '|'), [string][int]$date.FirstDayOfWeek)
    # U+202F, a narrow no-break space, is in none of the app's fonts: the ordinary no-break space.
    '            new[] { ' + (($fields | ForEach-Object { & $quote ($_ -replace "`u{202F}", "`u{00A0}") }) -join ', ') + ' },'
}
$text = @"
// Written by tools/cultures.ps1 from the PC's .NET: don't edit. A language a row: its code; decimal and group
// separators; its time format, and one with 12 hours; AM and PM; short and long dates; date and time separators;
// months, short months, both again as a date writes them; days, short days; and the week's first day.
namespace Silverdash360.Core
{
    internal static class CultureData
    {
        public static readonly string[][] Rows =
        {
$($lines -join "`n")
        };
    }
}
"@
$path = Join-Path $root 'src\Silverdash360\Core\CultureData.cs'
[IO.File]::WriteAllText($path, $text.Replace("`r`n", "`n") + "`n")
"$($cultures.Count) languages in $path"
