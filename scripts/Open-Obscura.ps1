param([switch]$Stage07Tests, [switch]$Stage08Tests, [switch]$Stage09Tests, [switch]$Stage10Tests, [switch]$Stage11Cases, [switch]$RefreshCasePresentation)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
$project = Join-Path $repoRoot 'src/Obscura.Web/Obscura.Web.csproj'
$psql = Join-Path $env:ProgramFiles 'PostgreSQL/18/bin/psql.exe'
$testStage = if ($Stage10Tests) { '10' } elseif ($Stage09Tests) { '09' } elseif ($Stage08Tests) { '08' } elseif ($Stage07Tests) { '07' }

function New-LocalPostgreSqlDatabase {
    if (-not (Test-Path -LiteralPath $psql)) {
        throw 'psql was not found in the PostgreSQL 18 installation folder.'
    }

    Write-Host 'First run. OBSCURA will create a local development database.'
    $postgresPassword = Read-Host 'Enter the local PostgreSQL password for postgres' -AsSecureString
    if ($postgresPassword.Length -eq 0) {
        $postgresPassword.Dispose()
        throw 'Open this file again and enter the local PostgreSQL password.'
    }

    $database = 'obscura_dev_' + [Guid]::NewGuid().ToString('N').Substring(0, 12)
    $passwordBytes = New-Object byte[] 24
    $random = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    try {
        $random.GetBytes($passwordBytes)
    }
    finally {
        $random.Dispose()
    }
    $appPassword = [BitConverter]::ToString($passwordBytes).Replace('-', '')

    $startInfo = New-Object System.Diagnostics.ProcessStartInfo
    $startInfo.FileName = $psql
    $startInfo.Arguments = '-X -w -q -v ON_ERROR_STOP=1 -d "host=127.0.0.1 hostaddr=127.0.0.1 port=5432 dbname=postgres user=postgres connect_timeout=5" -f -'
    $startInfo.UseShellExecute = $false
    $startInfo.RedirectStandardInput = $true
    $startInfo.RedirectStandardError = $true
    $startInfo.EnvironmentVariables['PGPASSWORD'] = [System.Net.NetworkCredential]::new('', $postgresPassword).Password

    # Pass credentials through the child environment and SQL through stdin.
    try {
        $process = [System.Diagnostics.Process]::Start($startInfo)
    }
    finally {
        $startInfo.EnvironmentVariables.Remove('PGPASSWORD')
        $postgresPassword.Dispose()
    }

    try {
        $errors = $process.StandardError.ReadToEndAsync()
        try {
            $process.StandardInput.WriteLine(@"
CREATE ROLE "$database" LOGIN PASSWORD '$appPassword';
CREATE DATABASE "$database" OWNER "$database";
"@)
            $process.StandardInput.Close()
        }
        catch [System.IO.IOException] {
            # psql can close stdin before reading SQL when authentication fails.
            if (-not $process.HasExited -and -not $process.WaitForExit(1000)) {
                throw
            }
        }
        $process.WaitForExit()
        if ($process.ExitCode -ne 0) {
            $details = $errors.GetAwaiter().GetResult().Replace($appPassword, '[hidden]').Trim()
            throw "PostgreSQL setup failed. Check the password and local service. `n$details"
        }
    }
    finally {
        $process.Dispose()
    }

    $connectionString = "Host=127.0.0.1;Port=5432;Database=$database;Username=$database;Password=$appPassword;Timeout=5"
    @{
        'ConnectionStrings:Obscura' = $connectionString
    } | ConvertTo-Json -Compress | & dotnet user-secrets set --project $project | Out-Null
    if ($LASTEXITCODE -ne 0) {
        throw "Database $database was created, but saving its connection settings failed."
    }

    Write-Host "Development database $database is ready."
}

try {
    Set-Location -LiteralPath $repoRoot
    & dotnet build $project --configuration Release
    if ($LASTEXITCODE -ne 0) {
        throw 'The OBSCURA build failed.'
    }

    if ([string]::IsNullOrWhiteSpace($env:ConnectionStrings__Obscura)) {
        Remove-Item -LiteralPath Env:ConnectionStrings__Obscura -ErrorAction SilentlyContinue
        $configuredConnection = & dotnet user-secrets list --project $project |
            Where-Object { $_ -match '^ConnectionStrings:Obscura\s*=\s*\S' }
        if ($LASTEXITCODE -ne 0) {
            throw 'Could not read the local connection settings.'
        }
        if (-not $configuredConnection) {
            if ($testStage) {
                throw "Use the migrated local OBSCURA database from Stage 04 to prepare the Stage $testStage cases."
            }
            if ($Stage11Cases -or $RefreshCasePresentation) {
                throw 'Use the migrated local OBSCURA database from Stage 04 to prepare the official cases.'
            }
            New-LocalPostgreSqlDatabase
        }
    }

    if ($testStage) {
        Write-Host "Preparing the Stage $testStage test cases on the local development database."
        & dotnet run --project $project --configuration Release --launch-profile http --no-build -- "--prepare-stage${testStage}-tests"
        if ($LASTEXITCODE -ne 0) {
            throw "The Stage $testStage test cases could not be prepared."
        }
        Write-Host 'When you see Now listening, sign in as Investigator at http://localhost:5080/Login'
        Write-Host 'Case library: http://localhost:5080/Cases'
        if ($Stage08Tests) {
            Write-Host 'Investigation test case: http://localhost:5080/Cases/st08-test-transfer/Room'
        }
        if ($Stage09Tests) {
            Write-Host 'Advanced investigation test case: http://localhost:5080/Cases/st09-test-ledger/Room'
        }
        if ($Stage10Tests) {
            Write-Host 'End-to-end test case (User): http://localhost:5080/Cases/st10-test-verdict/Room'
            Write-Host 'Draft playtest case (Admin): http://localhost:5080/Admin/Cases'
        }
    }

    if ($Stage11Cases) {
        $packs = (Resolve-Path -LiteralPath (Join-Path $repoRoot 'docs/case-packs')).Path
        Write-Host 'Validating the 13 case packages.'
        & dotnet run --project $project --configuration Release --launch-profile http --no-build -- --validate-case-packs $packs
        if ($LASTEXITCODE -ne 0) {
            throw 'Case-package validation failed. See the case code and reason above.'
        }

        Write-Host 'Preparing the six official cases in the configured local development database.'
        & dotnet run --project $project --configuration Release --launch-profile http --no-build -- --seed-official-cases $packs
        if ($LASTEXITCODE -ne 0) {
            throw 'The official cases could not be prepared. See the case code and reason above.'
        }
        Write-Host 'Official cases ready. After signing in as Investigator, open http://localhost:5080/Cases'
    }

    if ($RefreshCasePresentation) {
        $packs = (Resolve-Path -LiteralPath (Join-Path $repoRoot 'docs/case-packs')).Path
        & dotnet run --project $project --configuration Release --launch-profile http --no-build -- --refresh-official-case-presentation $packs
        if ($LASTEXITCODE -ne 0) {
            throw 'The case presentation update could not be applied.'
        }
    }

    Write-Host 'When you see Now listening, open http://localhost:5080/'
    Write-Host 'Database health check: http://localhost:5080/health'
    Write-Host 'Keep this window open while testing. Press Ctrl+C to stop OBSCURA.'
    & dotnet run --project $project --configuration Release --launch-profile http --no-build
    exit $LASTEXITCODE
}
catch {
    Write-Host $_.Exception.Message -ForegroundColor Red
    exit 1
}
