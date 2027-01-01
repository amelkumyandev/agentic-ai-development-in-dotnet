#requires -Version 7.0
[CmdletBinding()]
param([ValidateRange(0,20)][int] $Chapter, [switch] $NoRestore)

$ErrorActionPreference = 'Stop'
$selected = $PSBoundParameters.ContainsKey('Chapter')
function Invoke-CheckedDotNet {
    & dotnet @args
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet $($args -join ' ') failed with exit code $LASTEXITCODE."
    }
}

Push-Location -LiteralPath $PSScriptRoot
try {
    $solution = 'AgenticAI.slnx'
    [xml] $catalog = Get-Content -LiteralPath $solution -Raw
    $projects = @($catalog.SelectNodes('//Project') | ForEach-Object { $_.GetAttribute('Path') })
    $introduction = 'samples/MoveReceipt/MoveReceipt.csproj'
    if ($projects.Count -ne 21 -or $introduction -notin $projects) {
        throw 'Expected one introduction and twenty chapter projects.'
    }
    foreach ($number in 1..20) {
        $prefix = 'chapters/{0:D2}-' -f $number
        if (@($projects | Where-Object { $_.StartsWith($prefix) }).Count -ne 1) {
            throw "Expected exactly one project for chapter $number."
        }
    }
    if ($selected) {
        $prefix = if ($Chapter -eq 0) { 'samples/' } else { 'chapters/{0:D2}-' -f $Chapter }
        $projects = @($projects | Where-Object { $_.StartsWith($prefix) })
    }
    $target = if ($selected) { $projects[0] } else { $solution }
    if (-not $NoRestore) { Invoke-CheckedDotNet restore $target --locked-mode }
    Invoke-CheckedDotNet build $target -c Release --no-restore --nologo
    if ('chapters/05-RoomTools/RoomTools.csproj' -in $projects) {
        # Keep the publish restore separate from the ordinary build.
        Push-Location -LiteralPath 'chapters/05-RoomTools'
        try {
            $rid = [Runtime.InteropServices.RuntimeInformation]::RuntimeIdentifier
            Invoke-CheckedDotNet publish -r $rid -c Release --self-contained true '-p:PublishTrimmed=true' '-p:TrimMode=full' --artifacts-path obj/trim -o bin/trimmed
        }
        finally { Pop-Location }
    }
    foreach ($file in $projects) {
        Write-Host "`nRunning $file"
        Invoke-CheckedDotNet run --project $file -c Release --no-build --no-restore
        if ($file -eq 'chapters/05-RoomTools/RoomTools.csproj') {
            Invoke-CheckedDotNet run --project $file -c Release --no-build --no-restore -- publish
        }
    }
    Write-Host "All $($projects.Count) selected projects passed."
}
finally {
    Pop-Location
}
