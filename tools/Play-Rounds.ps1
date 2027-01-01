#requires -Version 7.3
[CmdletBinding()]
param(
    [ValidateSet('Codex','Claude')] [string] $Agent,
    [string] $Answers,
    [switch] $Final,
    [switch] $Live
)
$ErrorActionPreference = 'Stop'
$questions = Get-Content "$PSScriptRoot/Rounds.json" -Raw | ConvertFrom-Json
$task = @(
    'Solve these 21 independent, synthetic scheduling puzzles. No tools, files, code execution, web, or follow-up. Use only the text below.'
    'Return exactly 21 lines in order. Each line contains the two-digit ID, one space, the chosen letter A or B, one space, and the requested nonnegative integer in decimal. No units, headings or formatting. Both parts must be correct for one point.'
    foreach ($q in $questions) { "$($q[0]) $($q[1])" }
) -join "`n"
if ($Final) {
    $task = (Get-Content "$PSScriptRoot/../chapters/20-ReviewDesk/Final.txt" -Raw).Replace("`r`n","`n").TrimEnd()
}
if ($Live) {
    if (!$Agent -or $Answers) { throw 'Select one agent, without a recorded answer file.' }
    $directory = [IO.Directory]::CreateTempSubdirectory('BookRounds-')
    Push-Location -LiteralPath $directory.FullName
    try {
        if ($Agent -eq 'Claude') {
            if ($env:ANTHROPIC_API_KEY -or $env:ANTHROPIC_AUTH_TOKEN -or $env:ANTHROPIC_BASE_URL) {
                throw 'Use a subscription profile without API or gateway overrides.'
            }
            $auth = claude auth status | ConvertFrom-Json
            if ($LASTEXITCODE -or !$auth.loggedIn -or $auth.authMethod -ne 'claude.ai' -or
                $auth.apiProvider -ne 'firstParty' -or !$auth.subscriptionType) { throw 'Subscription required.' }
            $raw = & claude -p $task --model claude-opus-5-6 --effort high --no-session-persistence --strict-mcp-config --tools '' --permission-mode dontAsk --max-turns 1 --max-budget-usd 1 --verbose --output-format stream-json
            if ($LASTEXITCODE) { throw 'Claude Code did not complete the round.' }
            & "$PSScriptRoot/Confirm-BookModel.ps1" -Agent Claude -Lines $raw
            $event = @($raw)[-1] | ConvertFrom-Json
            if ($event.is_error -or $event.subtype -ne 'success' -or $event.num_turns -ne 1) { throw 'Check the Claude Code response.' }
            $response = $event.result
        } else {
            if ($env:OPENAI_API_KEY -or $env:CODEX_API_KEY -or $env:OPENAI_BASE_URL -or
                ((& codex login status 2>&1 | Out-String).Trim() -ne 'Logged in using ChatGPT')) {
                throw 'Use a ChatGPT session without API or gateway overrides.'
            }
            $raw = & codex exec --model gpt-6.3-astra -c 'model_reasoning_effort="high"' --ignore-user-config --no-read-memories --no-subagents --skip-git-repo-check --sandbox read-only --json $task
            if ($LASTEXITCODE) { throw 'Codex did not complete the round.' }
            & "$PSScriptRoot/Confirm-BookModel.ps1" -Agent Codex -Lines $raw
            $events = @($raw | ForEach-Object { $_ | ConvertFrom-Json })
            $other = @($events | Where-Object { $_.item -and $_.item.type -notin 'agent_message','reasoning' })
            $messages = @($events | Where-Object { $_.type -eq 'item.completed' -and $_.item.type -eq 'agent_message' })
            if ($other.Count -or $events[-1].type -ne 'turn.completed' -or $messages.Count -ne 1) { throw 'Check Codex events for unexpected actions.' }
            $response = $messages[0].item.text
        }
    }
    finally {
        Pop-Location
        if (!(Get-ChildItem -LiteralPath $directory.FullName -Force)) { $directory.Delete() }
    }
    # Only a valid answer sheet can be published. Preserve mistakes in the answers.
    if (!$response) { throw 'No answer received.' }
    $rows = $response.Trim() -split '\r?\n'
} elseif ($Answers) {
    $rows = @(Get-Content -LiteralPath $Answers)
} else {
    $task
    return
}
if ($Final) {
    if ($rows.Count -ne 1 -or $rows[0] -cnotmatch '^[0-9]+ [0-9]+ [0-9]+$') { throw 'Expected three counts.' }
    if ($Live) { $rows[0] } elseif ($rows[0] -ceq '5040 192 70') { 'Correct' } else { 'Incorrect' }
    return
}
if ($questions.Count -ne 21 -or $rows.Count -ne 21) { throw 'Expected exactly 21 answers.' }
$total = 0
for ($i=0; $i -lt 21; $i++) {
    $q = $questions[$i]
    if ($rows[$i] -cnotmatch "^$($q[0]) [AB] (0|[1-9][0-9]*)$") { throw "Malformed answer at $i." }
    $total += [int]($rows[$i] -ceq "$($q[0]) $($q[2]) $($q[3])")
}
if ($Live) { $rows } else { "$total/21 correct" }
