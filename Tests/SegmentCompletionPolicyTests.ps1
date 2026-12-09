$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
# The policy and its test are intentionally internal types (repo style), so Add-Type emits a
# "generated type is not public" warning; it is harmless and is suppressed to keep test output clean.
Add-Type -Path @(
    (Join-Path $root 'UI\Modes\SegmentCompletionPolicy.cs'),
    (Join-Path $root 'Tests\SegmentCompletionPolicyTests.cs')
) -WarningAction SilentlyContinue

$testType = [AppDomain]::CurrentDomain.GetAssemblies() |
    ForEach-Object { $_.GetType('TypeSunny.Tests.SegmentCompletionPolicyTests', $false) } |
    Where-Object { $_ -ne $null } |
    Select-Object -First 1

if ($null -eq $testType) {
    throw 'Unable to load SegmentCompletionPolicyTests.'
}

$main = $testType.GetMethod('Main', [System.Reflection.BindingFlags]'NonPublic, Static')
if ($null -eq $main) {
    throw 'Unable to find SegmentCompletionPolicyTests.Main.'
}

$exitCode = [int]$main.Invoke($null, @())
if ($exitCode -ne 0) {
    throw "SegmentCompletionPolicyTests failed with exit code $exitCode."
}

Write-Host 'SegmentCompletionPolicyTests passed.'
