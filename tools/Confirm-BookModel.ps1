#requires -Version 7.3
# Verify only the selected session. No project or service request is made here.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidateSet('Claude','Codex')][string] $Agent,
    [Parameter(Mandatory)][string[]] $Lines
)
$ErrorActionPreference = 'Stop'
$events = @($Lines | Where-Object { $_.Trim() } | ForEach-Object {
    $_ | ConvertFrom-Json -AsHashtable -Depth 100
})
if ($Agent -eq 'Claude') {
    $expected = 'claude-opus-5-6'
    $init = @($events | Where-Object { $_.type -eq 'system' -and $_.subtype -eq 'init' })
    $answers = @($events | Where-Object type -eq 'assistant')
    $models = @($events[-1].modelUsage.Keys)
    if ($init.Count -ne 1 -or $init[0].model -cne $expected -or !$answers.Count -or
        @($answers | Where-Object { $_.message.model -cne $expected }).Count -or
        $events[-1].type -ne 'result' -or $events[-1].is_error -or
        $models.Count -ne 1 -or $models[0] -cne $expected) {
        throw 'Cannot verify Opus 5.6 in the initial event, assistant replies and usage record.'
    }
    Write-Verbose "Claude Code reported $expected. The launcher requested high effort."
    return
}

# The exec event identifies a thread, but this client does not include the model
# in its command result. Read only metadata for the thread just started.
$id = $events[0].thread_id
if ($events[0].type -ne 'thread.started' -or
    $id -cnotmatch '^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$' -or
    $events[-1].type -ne 'turn.completed') {
    throw 'Expected one completed Codex thread with a session ID.'
}
$homeDir = if ($env:CODEX_HOME) { $env:CODEX_HOME } else { Join-Path $HOME '.codex' }
$folder = Join-Path $homeDir 'sessions'
$files = @(Get-ChildItem -LiteralPath $folder -Recurse -File -Filter "rollout-*-$id.jsonl")
if ($files.Count -ne 1 -or $files[0].LinkType) {
    throw 'Missing or ambiguous Codex session metadata. Leave the model comparison open.'
}
$matchesId = 0
$contexts = 0
foreach ($line in [IO.File]::ReadLines($files[0].FullName)) {
    $entry = $line | ConvertFrom-Json -AsHashtable -Depth 100
    if ($entry.type -eq 'session_meta') {
        if ($entry.payload.id -cne $id) { throw 'Wrong session ID.' }
        $matchesId++
    }
    if ($entry.type -eq 'turn_context') {
        if ($entry.payload.model -cne 'gpt-6.3-astra' -or $entry.payload.effort -cne 'high') {
            throw 'Expected GPT-6.3 Astra with high reasoning effort.'
        }
        $contexts++
    }
    if ($entry.payload.type -in 'model_reroute','model_changed') {
        throw 'Model changed within the session.'
    }
}
if ($matchesId -ne 1 -or !$contexts) { throw 'Incomplete Codex session metadata.' }
Write-Verbose 'Codex turn context recorded gpt-6.3-astra with high effort.'
