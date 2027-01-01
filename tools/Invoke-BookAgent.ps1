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

$task = "Run exactly the command below once in the repository root. Do not inspect files or run any other command. No pipes, filters, wrappers or redirections. Preserve the full output in the command event. Wait for the command to exit, polling the same session if needed. If a timeout option is available allow up to 300 seconds. If blocked, stop. In your chat reply give only the final count line or the first error.`n$command"
if (!$Live) {
    $model = if ($Agent -eq 'Claude') { 'claude-opus-5-6' } else { 'gpt-6.3-astra' }
    Write-Output "Preview for $Agent ($model, high effort). Add -Live to send this request to the selected service."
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
        $options = @('-p', $task, '--model', 'claude-opus-5-6', '--effort', 'high', '--verbose', '--output-format', 'stream-json',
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
        $lines = @(& codex exec --model gpt-6.3-astra -c 'model_reasoning_effort="high"' --ignore-user-config --no-read-memories --no-subagents --json --approve-for-me $task)
    }
    if ($LASTEXITCODE) { throw "$Agent exited with code $LASTEXITCODE." }
    & "$PSScriptRoot/Confirm-BookModel.ps1" -Agent $Agent -Lines $lines
    & "$PSScriptRoot/Read-BookRun.ps1" -Agent $Agent -Lines $lines -Command $command -Reference $reference
}
finally { Pop-Location }
