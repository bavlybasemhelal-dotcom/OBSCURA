param([string]$Database, [switch]$RunIntegrationTests)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root 'src/Obscura.Web/Obscura.Web.csproj'
$psql = Join-Path $env:ProgramFiles 'PostgreSQL/18/bin/psql.exe'
$oldMigrationConnection = $env:OBSCURA_MIGRATION_CONNECTION
$oldTestConnection = $env:OBSCURA_TEST_CONNECTION
$oldPgPassword = $env:PGPASSWORD

try {
    Set-Location -LiteralPath $root
    if (-not (Test-Path -LiteralPath $psql)) {
        throw 'PostgreSQL 18 psql was not found.'
    }

    $saved = $env:ConnectionStrings__Obscura
    if ([string]::IsNullOrWhiteSpace($saved)) {
        $prefix = 'ConnectionStrings:Obscura = '
        $output = & dotnet user-secrets list --project $project
        if ($LASTEXITCODE -ne 0) { throw 'Could not read the local OBSCURA connection settings.' }
        $entry = $output | Where-Object { $_.StartsWith($prefix) } | Select-Object -First 1
        if ($entry) { $saved = $entry.Substring($prefix.Length) }
    }

    if ([string]::IsNullOrWhiteSpace($saved)) {
        throw 'Run Open-OBSCURA.cmd once to configure the development connection.'
    }

    $connection = New-Object System.Data.Common.DbConnectionStringBuilder
    # Windows PowerShell otherwise treats ConnectionString as a new dictionary key.
    $connection.PSBase.ConnectionString = $saved
    $username = $connection['Username']
    if ($connection['Host'] -notin 'localhost', '127.0.0.1' -or
        ($connection.ContainsKey('Port') -and $connection['Port'] -ne '5432') -or
        $username -cnotmatch '\A[a-z_][a-z0-9_]{0,62}\z' -or
        [string]::IsNullOrWhiteSpace($connection['Password'])) {
        throw 'Use the local PostgreSQL connection created in Stage 01.'
    }

    $sourceDatabase = $connection['Database']
    $create = [string]::IsNullOrWhiteSpace($Database)
    if ($create) {
        $Database = 'obscura_test_stage02_' + [Guid]::NewGuid().ToString('N').Substring(0, 10)
    }
    if ($Database -cnotmatch '\Aobscura_test_stage02_[a-z0-9_]{1,35}\z' -or $Database -eq $sourceDatabase) {
        throw 'Choose a separate Stage 02 scratch database.'
    }

    & dotnet tool restore
    if ($LASTEXITCODE -ne 0) { throw 'Could not restore the local EF tool.' }
    & dotnet build '.\Obscura.sln' --configuration Release
    if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }

    Write-Host "Stage 02 test database: $Database"
    if ($create) {
        Write-Host 'Enter your postgres password when asked. Your existing OBSCURA database is not used.'
        & $psql -X -W -v ON_ERROR_STOP=1 -d 'host=127.0.0.1 hostaddr=127.0.0.1 port=5432 dbname=postgres user=postgres connect_timeout=5' -c "CREATE DATABASE `"$Database`" OWNER `"$username`";"
        if ($LASTEXITCODE -ne 0) { throw 'Could not create the scratch database.' }
    }

    $connection['Database'] = $Database
    $env:OBSCURA_MIGRATION_CONNECTION = $connection.PSBase.ConnectionString

    & dotnet ef database update --project $project --startup-project $project --configuration Release --no-build
    if ($LASTEXITCODE -ne 0) { throw "Migration failed on $Database." }
    & dotnet ef database update --project $project --startup-project $project --configuration Release --no-build
    if ($LASTEXITCODE -ne 0) { throw "Repeat migration failed on $Database." }

    $env:PGPASSWORD = $connection['Password']
    & $psql -X -w -v ON_ERROR_STOP=1 -d "host=127.0.0.1 hostaddr=127.0.0.1 port=5432 dbname=$Database user=$username connect_timeout=5" -f '.\tests\Obscura.Tests\Sql\Stage02Acceptance.sql'
    if ($LASTEXITCODE -ne 0) { throw "The SQL acceptance script reported a failure on $Database." }

    if ($RunIntegrationTests) {
        $env:OBSCURA_TEST_CONNECTION = $connection.PSBase.ConnectionString
        & dotnet test '.\tests\Obscura.Tests\Obscura.Tests.csproj' --configuration Release --no-build --filter 'FullyQualifiedName~PostgreSqlCaseSchemaTests|FullyQualifiedName~CaseAuthoringRulesTests'
        if ($LASTEXITCODE -ne 0) { throw 'The optional Stage 02 tests reported a failure.' }
    }

    Write-Host "Stage 02 SQL checks completed on $Database."
}
catch {
    Write-Host $_.Exception.Message -ForegroundColor Red
    exit 1
}
finally {
    $env:OBSCURA_MIGRATION_CONNECTION = $oldMigrationConnection
    $env:OBSCURA_TEST_CONNECTION = $oldTestConnection
    $env:PGPASSWORD = $oldPgPassword
}
