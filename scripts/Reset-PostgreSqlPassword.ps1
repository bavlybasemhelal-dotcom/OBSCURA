#Requires -RunAsAdministrator
$ErrorActionPreference = 'Stop'

try {
    $service = Get-CimInstance Win32_Service -Filter "Name='postgresql-x64-18'"
    if (-not $service -or $service.State -ne 'Running') {
        throw 'The local PostgreSQL 18 service must be running to reset its password.'
    }

    $dataPath = [regex]::Match($service.PathName, '(?i)-D\s+"([^"]+)"').Groups[1].Value
    $psql = Join-Path $env:ProgramFiles 'PostgreSQL/18/bin/psql.exe'
    if (-not $dataPath -or -not (Test-Path -LiteralPath $psql)) {
        throw 'The local PostgreSQL 18 installation is in an unexpected location.'
    }

    $hba = Join-Path $dataPath 'pg_hba.conf'
    $backup = "$hba.obscura-recovery.bak"
    if (Test-Path -LiteralPath $backup) {
        [System.IO.File]::Replace($backup, $hba, [NullString]::Value)
        Write-Host 'Original authentication settings restored. Reopen this file if you still need to reset the password.'
        exit 0
    }

    $temporary = "$hba.obscura-$([Guid]::NewGuid().ToString('N')).tmp"
    $rule = "host postgres postgres 127.0.0.1/32 trust`r`n"
    $original = [System.IO.File]::ReadAllText($hba)
    try {
        # Keep the original file as a backup and limit the temporary rule to loopback.
        [System.IO.File]::WriteAllText($temporary, $rule + $original)
        [System.IO.File]::Replace($temporary, $hba, $backup)

        Write-Host 'Enter the new password twice when prompted. Your input is hidden.'
        & $psql -X -w -v ON_ERROR_STOP=1 -d 'host=127.0.0.1 hostaddr=127.0.0.1 port=5432 dbname=postgres user=postgres connect_timeout=5' -c '\password postgres'
        if ($LASTEXITCODE -ne 0) {
            throw 'PostgreSQL could not reset the password. See the error above.'
        }
    }
    finally {
        if (Test-Path -LiteralPath $backup) {
            [System.IO.File]::Replace($backup, $hba, [NullString]::Value)
            Write-Host 'Original PostgreSQL authentication settings restored.'
        }
        if (Test-Path -LiteralPath $temporary) {
            Remove-Item -LiteralPath $temporary
        }
    }
    Write-Host 'Password reset complete. Open Open-OBSCURA.cmd and use the new password.'
}
catch {
    Write-Host $_.Exception.Message -ForegroundColor Red
    exit 1
}
