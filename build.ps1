$ErrorActionPreference = "Stop"

$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) {
    throw "csc.exe not found: $csc"
}

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$sourceFile = Join-Path $scriptDir "Program.cs"
$outputFile = Join-Path $scriptDir "HelloGravity.exe"

& $csc /nologo /target:winexe /codepage:65001 /utf8output /optimize+ /reference:System.Windows.Forms.dll "/out:$outputFile" "$sourceFile"
if ($LASTEXITCODE -ne 0) {
    throw "Build failed (exit code: $LASTEXITCODE)"
}

Write-Host "Build succeeded: $outputFile"
