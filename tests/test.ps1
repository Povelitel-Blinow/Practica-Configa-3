$runner = Join-Path $PSScriptRoot '..\run.bat'
$source = Join-Path $PSScriptRoot 'spec.yaml'
$actual = & $runner $source 'result.bin' --test
if ($LASTEXITCODE -ne 0) { exit 1 }
$expected = @('A=5, B=447', 'A=3', 'A=4, B=507', 'A=7, B=61')
if (($actual -join "`n") -cne ($expected -join "`n")) {
    throw "Unexpected assembler output: $actual"
}
Write-Output 'OK: all four instructions match the specification.'
