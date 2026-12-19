# SPDX-License-Identifier: MIT
$name = 'MSIInstaller'
$program = 'Program'
$privacy = 'Privacy'
$root = Split-Path $PSScriptRoot -Parent
$output = Join-Path $root 'build'
$license = Join-Path $root 'LICENSE'
$ErrorActionPreference = 'Stop'
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$refs = Join-Path ([Environment]::GetFolderPath('ProgramFilesX86')) 'Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8'
$null = New-Item -ItemType Directory -Force -Path $output
$options = @(
    '/nologo', '/optimize+', '/codepage:65001', '/platform:anycpu', "/lib:$refs",
    '/reference:System.Net.Http.dll', '/reference:System.Runtime.Serialization.dll',
    '/reference:System.Drawing.dll', '/reference:System.Windows.Forms.dll',
    "/resource:$license,Notices", "/resource:$PSScriptRoot\$privacy.txt,Privacy",
    "$PSScriptRoot\AppInfo.cs", "$PSScriptRoot\$program.cs"
)
& $csc /target:winexe "/out:$output\$name.exe" @options
if ($LASTEXITCODE) { throw 'Application build failed' }
& $csc /target:exe /main:InfoTests "/out:$output\InfoTests.exe" @options "$PSScriptRoot\InfoTests.cs"
if ($LASTEXITCODE) { throw 'Test build failed' }
Push-Location $output
try {
    & .\InfoTests.exe
    if ($LASTEXITCODE) { throw 'Application checks failed' }
} finally { Pop-Location }
$hash = (Get-FileHash -LiteralPath "$output\$name.exe" -Algorithm SHA256).Hash.ToLowerInvariant()
[IO.File]::WriteAllText("$output\SHA256SUMS.txt", "$hash  $name.exe`n", [Text.Encoding]::ASCII)
