$runner = Join-Path $PSScriptRoot '..\run.bat'
$source = Join-Path $PSScriptRoot 'spec.yaml'
$result = [System.IO.Path]::GetTempFileName()
$dump = [System.IO.Path]::GetTempFileName()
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
    & $runner (Join-Path $PSScriptRoot 'copy.yaml') $result
    if ($LASTEXITCODE -ne 0) { throw 'Could not assemble copy.yaml.' }
    & $runner --run $result $dump 0 6
    if ($LASTEXITCODE -ne 0) { throw 'Could not execute copy program.' }
    $rows = Get-Content -LiteralPath $dump
    $expectedRows = @('address,value', '0,11', '1,22', '2,33', '3,0', '4,11', '5,22', '6,33')
    if (($rows -join "`n") -cne ($expectedRows -join "`n")) {
        throw "Unexpected copy program dump: $rows"
    }
    & $runner (Join-Path $PSScriptRoot 'or.yaml') $result
    if ($LASTEXITCODE -ne 0) { throw 'Could not assemble or.yaml.' }
    & $runner --run $result $dump 65 66
    if ($LASTEXITCODE -ne 0) { throw 'Could not execute OR program.' }
    $rows = Get-Content -LiteralPath $dump
    if (($rows -join "`n") -cne (@('address,value', '65,12', '66,14') -join "`n")) {
        throw "Unexpected OR program dump: $rows"
    }
} finally {
    Remove-Item -LiteralPath $result,$dump
}
Write-Output 'OK: instruction encoding, array copy and bitwise OR match the specification.'
