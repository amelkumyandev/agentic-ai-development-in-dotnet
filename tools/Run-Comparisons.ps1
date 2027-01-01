#requires -Version 7.0
[CmdletBinding()]
param(
    [ValidateRange(0,20)] [int] $Chapter,
    [ValidatePattern('^[a-z]+$')] [string] $Case,
    [switch] $Full
)

# Start in a prepared checkout. Never restore, build, evaluate Markdown as code or call a model.
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$root = Split-Path -Parent $PSScriptRoot
$cases = Get-Content -Raw -LiteralPath "$PSScriptRoot/cases.json" | ConvertFrom-Json

function Get-ExpectedOutput([string] $Directory, [string] $Command) {
    $guide = Get-Content -LiteralPath "$Directory/Comparison.md" -Raw
    $guide = $guide.Replace("`r`n", "`n")
    # Stop at another command so a missing transcript cannot borrow the next case's output.
    $sections = $guide -csplit '(?m)^(?=`dotnet run -c Release --no-build)'
    $matched = @($sections | Where-Object { $_.StartsWith('`' + $Command + "```n") })
    if ($matched.Count -ne 1 -or $matched[0] -cnotmatch '(?ms)^```text\n(.*?)^```$') {
        throw "Expected one documented command and a text transcript for $Command in $Directory."
    }
    return $Matches[1]
}

function Convert-RunIds([string] $Transcript) {
    # Preserve the relationship between events. Reusing one ID across both runs must still fail.
    $ids = @{}
    return [regex]::Replace($Transcript, '(?m)^[0-9a-f]{32}(?= [123] )', {
        param($token)
        if (!$ids.ContainsKey($token.Value)) { $ids[$token.Value] = $ids.Count + 1 }
        return '<run-' + $ids[$token.Value] + '>'
    })
}

function Get-Highlight([string] $Template, [string] $Transcript) {
    # One-based references. {7} shows a complete line and {7:2} shows its second word.
    $lines = $Transcript.TrimEnd("`n").Split("`n")
    return [regex]::Replace($Template, '\{([1-9]\d*)(?::([1-9]\d*))?\}', {
        param($token)
        $line = $lines[[int]$token.Groups[1].Value - 1].Trim()
        if ($token.Groups[2].Success) {
            return ($line -split '\s+')[[int]$token.Groups[2].Value - 1]
        }
        return $line -replace '\s+', ' '
    })
}

function Invoke-Comparison([string] $Directory, [string[]] $Arguments) {
    $start = [Diagnostics.ProcessStartInfo]::new('dotnet')
    $start.WorkingDirectory = $Directory
    $start.UseShellExecute = $false
    $start.RedirectStandardOutput = $true
    $start.RedirectStandardError = $true
    $start.Environment['DOTNET_CLI_TELEMETRY_OPTOUT'] = '1'
    $start.Environment['DOTNET_NOLOGO'] = '1'
    foreach ($word in $Arguments) { $start.ArgumentList.Add($word) }
    $child = [Diagnostics.Process]::Start($start)
    try {
        $output = $child.StandardOutput.ReadToEndAsync()
        $errors = $child.StandardError.ReadToEndAsync()
        if (!$child.WaitForExit(60000)) {
            $child.Kill($true)
            throw "60 second limit exceeded in $Directory."
        }
        if ($child.ExitCode -ne 0 -or $errors.Result.Length -gt 0) {
            throw "Unexpected exit or stderr in $Directory (exit $($child.ExitCode)). $($errors.Result)"
        }
        return $output.Result.Replace("`r`n", "`n")
    }
    finally { $child.Dispose() }
}

$byChapter = $PSBoundParameters.ContainsKey('Chapter')
$selected = @($cases | Where-Object {
    (!$byChapter -or $_.chapter -eq $Chapter) -and (!$Case -or $_.case -eq $Case)
})
if (!$selected.Count) { throw 'No matching comparison. See tools/cases.json.' }

$passed = 0
foreach ($entry in $selected) {
    $id = '{0:D2}/{1}' -f [int]$entry.chapter, $entry.case
    $directory = Join-Path $root $entry.project
    $arguments = @('run', '-c', 'Release', '--no-build')
    if ($entry.case -ne 'default') { $arguments += '--', $entry.case }
    $command = 'dotnet ' + ($arguments -join ' ')
    $expected = Get-ExpectedOutput $directory $command
    if ($Full) { Write-Output "[$($entry.project)] $command" }
    $actual = Invoke-Comparison $directory $arguments
    if ($Full) { Write-Output ($actual.TrimEnd("`n") + "`nExit 0") }
    $observed = $actual
    if ($entry.chapter -eq 13) {
        $observed = Convert-RunIds $actual
        $expected = Convert-RunIds $expected
    }
    if (!$observed.Equals($expected, [StringComparison]::Ordinal)) {
        $a = $observed.Split("`n")
        $b = $expected.Split("`n")
        $i = 0
        while ($i -lt [Math]::Min($a.Count, $b.Count) -and $a[$i].Equals($b[$i])) { $i++ }
        throw "$id differs from $($entry.project)/Comparison.md at line $($i + 1). Rerun with -Full."
    }
    Write-Output "$id PASS $(Get-Highlight $entry.summary $actual)"
    $passed++
}
Write-Output "$passed/$($selected.Count) matched the published transcripts. All exits 0."
