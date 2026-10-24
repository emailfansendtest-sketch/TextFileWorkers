param(
    [switch]$SkipBuild
)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
if (-not $SkipBuild) {
    dotnet build (Join-Path $repoRoot 'TextFileWorkers.sln') -c Release
    if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
}

$base = Join-Path ([System.IO.Path]::GetTempPath()) ("TextFileWorkers-smoke-" + [guid]::NewGuid().ToString('N'))
[System.IO.Directory]::CreateDirectory($base) | Out-Null
$inputPath = Join-Path $base 'input.txt'
$outputPath = Join-Path $base 'output.txt'
$markerPath = Join-Path $base 'preserve-me.txt'
[System.IO.File]::WriteAllText($markerPath, 'sentinel')
[System.IO.File]::WriteAllText($inputPath, "9. Banana`n1. Apple`n2. Banana`n", [System.Text.UTF8Encoding]::new($false))
try {
    dotnet run --no-build --project (Join-Path $repoRoot 'TextFileSorter/TextFileSorter.csproj') -c Release -- --input $inputPath --output $outputPath --temp-dir $base --crlf
    if ($LASTEXITCODE -ne 0) { throw 'Sorter failed' }
    if (-not [System.IO.File]::Exists($markerPath)) { throw 'Existing file in temp base was deleted' }
    if ([System.IO.File]::ReadAllText($markerPath) -ne 'sentinel') { throw 'Existing file in temp base was modified' }

    $actual = [System.IO.File]::ReadAllText($outputPath)
    $expected = "1. Apple`r`n2. Banana`r`n9. Banana`r`n"
    if ($actual -cne $expected) { throw "Unexpected sorted/CRLF output: $actual" }
    $leaks = @(Get-ChildItem -LiteralPath $base -Directory -Filter 'sort_*')
    if ($leaks.Count -ne 0) { throw "Uncleaned workspaces: $($leaks.Count)" }

    Write-Host 'Sorter smoke PASS: ordering, CRLF, temp-base preservation and cleanup.'
}
finally {
    if ([System.IO.Directory]::Exists($base)) {
        [System.IO.Directory]::Delete($base, $true)
    }
}
