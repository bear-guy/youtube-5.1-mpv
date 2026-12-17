# Builds YtMpv51.exe and Setup.exe with the C# compiler of the .NET Framework (nothing to install).
$ErrorActionPreference = 'Stop'
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$tools = Join-Path $PSScriptRoot 'Tools.cs'

foreach ($name in 'YtMpv51', 'Setup') {
    $dir = Join-Path $PSScriptRoot $name
    $out = Join-Path $dir "$name.exe"
    & $csc /nologo /codepage:65001 /target:winexe /optimize+ "/out:$out" `
        /r:System.Windows.Forms.dll (Join-Path $dir "$name.cs") $tools
    if ($LASTEXITCODE -ne 0) { throw "Build failed: $name" }
    "Built: $out"
}
