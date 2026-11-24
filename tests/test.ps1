$runner = Join-Path $PSScriptRoot '..\run.bat'
$source = Join-Path $PSScriptRoot 'spec.yaml'
$result = [System.IO.Path]::GetTempFileName()
$expected = @(
    '0xFD, 0x0D, 0x00, 0x00, 0x00'
    '0x03'
    '0xDC, 0x0F, 0x00, 0x00, 0x00'
    '0xEF, 0x01'
    'Size: 13 bytes'
)
try {
    $actual = & $runner $source $result --test
    if ($LASTEXITCODE -ne 0 -or ($actual -join "`n") -cne ($expected -join "`n")) {
        throw "Unexpected assembler output: $actual"
    }
    $bytes = [System.IO.File]::ReadAllBytes($result)
    if ([BitConverter]::ToString($bytes) -cne 'FD-0D-00-00-00-03-DC-0F-00-00-00-EF-01') {
        throw 'Unexpected binary file contents.'
    }
} finally {
    Remove-Item -LiteralPath $result
}
Write-Output 'OK: all four instructions match the specification.'
