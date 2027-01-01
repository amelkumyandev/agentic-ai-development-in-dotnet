#requires -Version 7.3
# Narrow reader for the CLI event shapes in the companion. Never execute a recorded command.
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [ValidateSet('Codex','Claude')] [string] $Agent,
    [Parameter(Mandatory)] [string[]] $Lines,
    [Parameter(Mandatory)] [string] $Command,
    [Parameter(Mandatory)] [string] $Reference
)
$ErrorActionPreference = 'Stop'
$events = @($Lines | Where-Object { $_.Trim() } | ForEach-Object { $_ | ConvertFrom-Json -AsHashtable -Depth 60 })
if ($Agent -eq 'Codex') {
    $calls = @($events | Where-Object {
        $_.type -eq 'item.completed' -and $_.item.type -eq 'command_execution'
    })
    $begun = @($events | Where-Object { $_.type -eq 'item.started' -and $_.item.type -eq 'command_execution' })
    $other = @($events | Where-Object {
        $_.type -in 'error','turn.failed' -or
        ($_.type -like 'item.*' -and $_.item.type -notin 'agent_message','reasoning','command_execution','tool_call') -or
        ($_.item.type -eq 'tool_call' -and $_.item.tool -notin 'exec','wait')
    })
    if ($other.Count -or $begun.Count -ne 1 -or $calls.Count -ne 1 -or !$begun[0].item.id -or
        $begun[0].item.id -cne $calls[0].item.id -or $begun[0].item.command -cne $calls[0].item.command -or $calls[0].item.status -ne 'completed' -or
        $calls[0].item.exit_code -cne 0 -or $events[-1].type -ne 'turn.completed') {
        throw 'Expected a single successful command and a completed Codex turn.'
    }
    $invocation = $calls[0].item.command
    $observed = $calls[0].item.aggregated_output
    # The outer pwsh may omit -NoProfile. Match the inner command exactly.
    $wrapper = '^"[^"]*\\pwsh\.exe"(?: -NoProfile)? -Command [''"]' + [regex]::Escape($Command) + '[''"]$'
    if ($invocation -cne $Command -and $invocation -cnotmatch $wrapper) {
        throw 'Unexpected Codex command. Inspect the recorded invocation.'
    }
} else {
    $tools = @($events | Where-Object type -eq 'assistant' | ForEach-Object { $_.message.content } |
        Where-Object type -eq 'tool_use')
    $users = @($events | Where-Object type -eq 'user' | Where-Object { $_.tool_use_result })
    $result = $events[-1]
    if ($result.permission_denials.Count -or $result.safety_stops -or
        $tools.Count -ne 1 -or $tools[0].name -ne 'Bash' -or $users.Count -ne 1 -or
        $result.type -ne 'result' -or $result.subtype -ne 'success' -or $result.is_error -ne $false) {
        throw 'Expected one Bash call, one tool response and a successful Claude Code turn.'
    }
    $response = $users[0].message.content[0]
    $tool = $users[0].tool_use_result
    if (!$tools[0].id -or $response.tool_use_id -cne $tools[0].id -or
        $response.type -ne 'tool_result' -or $response.is_error -ne $false -or
        $tool.interrupted -ne $false -or $tool.stderr -or $response.content -cne $tool.stdout) {
        throw 'Unmatched, incomplete or failed Claude Code tool response.'
    }
    $invocation = $tools[0].input.command
    $root = (Split-Path -Parent $PSScriptRoot).Replace('\','/')
    if ($invocation -cne $Command -and $invocation -cne ('cd "' + $root + '" && ' + $Command)) {
        throw 'Unexpected Claude Code command. Inspect the recorded invocation.'
    }
    $observed = $tool.stdout
}

function Convert-Transcript([string] $Text) {
    $ids = @{}
    $text = $Text.Replace("`r`n", "`n").TrimEnd("`n")
    # Accept new IDs only in the three event positions of the RunHost transcript.
    return [regex]::Replace($text, '(?m)^[0-9a-f]{32}(?= (?:1 Reading|2 Found Birch|3 Read complete)$)', {
        param($token)
        if (!$ids.ContainsKey($token.Value)) { $ids[$token.Value] = $ids.Count + 1 }
        return '<run-' + $ids[$token.Value] + '>'
    })
}
if (!$observed -or $Reference -cnotmatch '(?m)^\d+/\d+ matched the published transcripts\. All exits 0\.\s*\z' -or
    !(Convert-Transcript $Reference).Equals((Convert-Transcript $observed), [StringComparison]::Ordinal)) {
    throw 'Tool output differs from the direct run. Check truncation, case order, IDs and effects.'
}
$observed.Replace("`r`n", "`n").TrimEnd("`n")
