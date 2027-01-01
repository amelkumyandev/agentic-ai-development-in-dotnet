#requires -Version 7.3
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [ValidateSet('Codex','Claude')] [string] $Agent,
    [ValidateRange(0,20)] [int] $Chapter,
    [ValidatePattern('^[a-z]+\z')] [string] $Case,
    [switch] $Full,
    [switch] $Live
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$command = 'pwsh -NoProfile -File tools/Run-Comparisons.ps1'
if ($PSBoundParameters.ContainsKey('Chapter')) { $command += " -Chapter $Chapter" }
if ($Case) { $command += " -Case $Case" }
if ($Full) { $command += ' -Full' }

$task = @"
Run exactly this one command once in the repository root and wait for completion. Use a foreground shell with a 300000 ms timeout. Keep the complete command output in the tool event. Do not add a pipe, tail, redirection, filter or wrapper. Do not change files or run other commands. If blocked, stop. In your final chat reply alone, report the count line or the first error.
$command
"@
if (!$Live) {
    Write-Output "Preview for $Agent. Add -Live to send this request to the selected service."
    Write-Output $task
    return
}

# Build the accepted argument list locally. Run the full test before using a subscription.
$arguments = @{}
if ($PSBoundParameters.ContainsKey('Chapter')) { $arguments.Chapter = $Chapter }
if ($Case) { $arguments.Case = $Case }
if ($Full) { $arguments.Full = $true }
$reference = (& "$PSScriptRoot/Run-Comparisons.ps1" @arguments) -join "`n"

Push-Location -LiteralPath $root
try {
    if ($Agent -eq 'Claude') {
        if ($env:ANTHROPIC_API_KEY -or $env:ANTHROPIC_AUTH_TOKEN -or $env:ANTHROPIC_BASE_URL) {
            throw 'This example requires a subscription session without an API key or gateway override.'
        }
        $auth = claude auth status | ConvertFrom-Json
        if ($LASTEXITCODE -or !$auth.loggedIn -or $auth.authMethod -ne 'claude.ai' -or
            $auth.apiProvider -ne 'firstParty' -or !$auth.subscriptionType) {
            throw 'Sign in to Claude Code with your subscription first.'
        }
        $options = @('-p', $task, '--verbose', '--output-format', 'stream-json',
            '--no-session-persistence', '--strict-mcp-config', '--permission-mode', 'dontAsk',
            '--tools', 'Bash', '--allowedTools', "Bash($command)", '--max-turns', '3',
            '--max-budget-usd', '1')
        $lines = @(& claude @options)
    } else {
        if ($env:OPENAI_API_KEY -or $env:CODEX_API_KEY -or $env:OPENAI_BASE_URL) {
            throw 'This example requires a ChatGPT session without an API key or gateway override.'
        }
        $login = (& codex login status 2>&1 | Out-String).Trim()
        if ($LASTEXITCODE -or $login -ne 'Logged in using ChatGPT') {
            throw 'Sign in to Codex with ChatGPT first.'
        }
        $lines = @(& codex exec --ignore-user-config --no-read-memories --no-subagents --ephemeral --json --approve-for-me $task)
    }
    if ($LASTEXITCODE) { throw "$Agent exited with code $LASTEXITCODE." }
    & "$PSScriptRoot/Read-BookRun.ps1" -Agent $Agent -Lines $lines -Command $command -Reference $reference
}
finally { Pop-Location }
