#Requires -Version 7

<#
.SYNOPSIS
Builds the examples and starts them in Godot.

.DESCRIPTION
Godot .NET is taken from the GODOT variable, from PATH, or from the default install folder; without
GODOT the newest version found wins. The examples need the Godot version their project targets.

run-example.cmd in the repository root calls this script.

.EXAMPLE
.\Run-Example.ps1
Builds the examples and starts them.
#>
<#---
name: Run-Example
kind: cmd
description: Builds the examples and starts them in Godot.
version: 1.0.0
---#>
[CmdletBinding()]
param()

. (Join-Path $PSScriptRoot "Common.ps1")

function Find-Godot {
    # An explicit GODOT may point to a missing file; the caller reports that.
    if ($env:GODOT) { return $env:GODOT }

    $onPath = Get-Command 'godot*mono*win64.exe' -ErrorAction Ignore | ForEach-Object Source
    $installed = Get-ChildItem (Join-Path $env:ProgramFiles 'Godot') -Recurse -Filter 'Godot_v*_mono_win64.exe' -ErrorAction Ignore |
        ForEach-Object FullName
    @($onPath) + @($installed) |
        Where-Object { $_ -and $_ -notmatch '_console' } |
        Sort-Object { [version][regex]::Match($_, 'v(\d+(\.\d+)+)').Groups[1].Value } |
        Select-Object -Last 1
}

$examplesDir = Join-Path (Get-RepositoryRoot) "src/usage"
Set-Location $examplesDir

$godot = Find-Godot
if (-not $godot -or -not (Test-Path -LiteralPath $godot)) {
    Stop-Script -Reason Precondition -Message "Godot .NET was not found. Set GODOT to the path of the Godot .NET executable."
}

Invoke-Tool -FilePath "dotnet" `
    -Arguments (@("build", "GodotSharpSome.Examples.csproj") + (Get-DotnetVerbosityArgs -NoLogo)) `
    -FailReason Build -FailMessage "The build failed."

# A fresh checkout has no imported resources yet; the examples cannot start without them.
if (-not (Test-Path ".godot/imported")) {
    & $godot --headless --path . --import
}

Start-Process -FilePath $godot -ArgumentList "--path", "."
