# Copyright © NCode Group
# SPDX-License-Identifier: Apache-2.0

<#
.SYNOPSIS
    Publishes the Native AOT smoke application and runs it.

.DESCRIPTION
    Publishes tests/NCode.PasswordGenerator.AotSmoke with PublishAot, which compiles the application and the library
    to native code and fails on any trim or AOT warning, checks that the output is a native executable with no
    managed library beside it, runs it, and fails unless it exits 0. Prints PASSED or FAILED as its last line and
    exits 1 on a failure.

    Native AOT links with the platform's native toolchain: the "Desktop development with C++" workload of Visual
    Studio or its Build Tools on Windows, or clang and zlib1g-dev on Ubuntu. CI runs it in the native-aot job of
    .github/workflows/ci.yml (ADR-1006).

.PARAMETER Configuration
    The build configuration to publish. Defaults to Release.

.PARAMETER Output
    The folder that holds the output. The script publishes into its NCode.PasswordGenerator.AotSmoke subfolder,
    which it empties first, and leaves the rest of the folder as it is. Defaults to artifacts.

.EXAMPLE
    ./build/Test-Aot.ps1
#>
#Requires -Version 7.6
[CmdletBinding()]
param(
    [string]$Configuration = 'Release',
    [string]$Output = (Join-Path (Split-Path -Parent $PSScriptRoot) 'artifacts')
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$name = 'NCode.PasswordGenerator.AotSmoke'
$project = Join-Path (Join-Path (Join-Path $root 'tests') $name) "$name.csproj"
$publish = Join-Path $Output $name
if (Test-Path -LiteralPath $publish) { Remove-Item -LiteralPath $publish -Recurse -Force }

dotnet publish $project --configuration $Configuration --output $publish --nologo
if ($LASTEXITCODE) {
    'Native AOT smoke: FAILED, the publish exited with code ' + $LASTEXITCODE
    exit 1
}

$executable = Join-Path $publish ($IsWindows ? "$name.exe" : $name)
if (-not (Test-Path -LiteralPath $executable)) {
    "Native AOT smoke: FAILED, the publish wrote no $executable"
    exit 1
}
if (Test-Path -LiteralPath (Join-Path $publish 'NCode.PasswordGenerator.dll')) {
    'Native AOT smoke: FAILED, the output holds the managed library, so it is not a native image'
    exit 1
}

& $executable
if ($LASTEXITCODE) {
    "Native AOT smoke: FAILED, the application exited with code $LASTEXITCODE"
    exit 1
}
'Native AOT smoke: PASSED'
exit 0
