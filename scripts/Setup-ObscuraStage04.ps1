param([switch]$ResetAdminPassword)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root 'src/Obscura.Web/Obscura.Web.csproj'
$app = Join-Path $root 'src/Obscura.Web/bin/Release/net11.0/Obscura.Web.dll'
$appHost = [System.IO.Path]::ChangeExtension($app, '.exe')
$oldMigrationConnection = $env:OBSCURA_MIGRATION_CONNECTION
$oldAppConnection = $env:ConnectionStrings__Obscura
$oldAdminEmail = $env:IdentitySetup__AdminEmail
$oldAdminPassword = $env:IdentitySetup__AdminPassword
$password = $null
$confirmation = $null

try {
    Set-Location -LiteralPath $root
    $saved = $env:ConnectionStrings__Obscura
    if ([string]::IsNullOrWhiteSpace($saved)) {
        $prefix = 'ConnectionStrings:Obscura = '
        $lines = & dotnet user-secrets list --project $project
        if ($LASTEXITCODE -ne 0) { throw 'Could not read the saved OBSCURA connection.' }
        $entry = $lines | Where-Object { $_.StartsWith($prefix) } | Select-Object -First 1
        if ($entry) { $saved = $entry.Substring($prefix.Length) }
    }

    if ([string]::IsNullOrWhiteSpace($saved)) {
        throw 'Configure the local development database with Open-OBSCURA.cmd first.'
    }

    $connection = New-Object System.Data.Common.DbConnectionStringBuilder
    $connection.PSBase.ConnectionString = $saved
    $database = $connection['Database']
    if ($connection['Host'] -notin 'localhost', '127.0.0.1' -or
        ($connection.ContainsKey('Port') -and $connection['Port'] -ne '5432') -or
        $database -cnotmatch '\Aobscura_dev(?:_[a-z0-9_]+)?\z') {
        throw 'Choose the dedicated local obscura_dev development database for account setup.'
    }

    if (Get-Process -Name 'Obscura.Web' -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $appHost }) {
        throw 'Stop the running OBSCURA window with Ctrl+C, then open this file again.'
    }

    & dotnet build $project --configuration Release
    if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }

    Write-Host "OBSCURA development database: $database"
    $email = Read-Host 'Admin email'
    $password = Read-Host 'Admin password (12+ characters, upper/lowercase, number and symbol)' -AsSecureString
    $confirmation = Read-Host 'Repeat Admin password' -AsSecureString
    $plain = [System.Net.NetworkCredential]::new('', $password).Password
    if ($plain -cne [System.Net.NetworkCredential]::new('', $confirmation).Password) {
        throw 'The passwords do not match.'
    }

    if (-not $ResetAdminPassword) {
        & dotnet tool restore
        if ($LASTEXITCODE -ne 0) { throw 'Could not restore the EF command-line tool.' }
        $env:OBSCURA_MIGRATION_CONNECTION = $saved
        & dotnet ef database update --project $project --startup-project $project --configuration Release --no-build
        if ($LASTEXITCODE -ne 0) { throw 'Could not apply the Identity and case schema.' }
    }

    $env:ConnectionStrings__Obscura = $saved
    $env:IdentitySetup__AdminEmail = $email
    $env:IdentitySetup__AdminPassword = $plain
    $mode = if ($ResetAdminPassword) { '--reset-admin-password' } else { '--setup-identity' }
    & dotnet $app $mode
    if ($LASTEXITCODE -ne 0) { throw 'The local Identity setup did not complete.' }

    Write-Host 'Open Open-OBSCURA.cmd to start the site. Admin sign-in: http://localhost:5080/Admin/Login'
}
catch {
    Write-Host $_.Exception.Message -ForegroundColor Red
    exit 1
}
finally {
    $env:IdentitySetup__AdminPassword = $oldAdminPassword
    $env:IdentitySetup__AdminEmail = $oldAdminEmail
    $env:ConnectionStrings__Obscura = $oldAppConnection
    $env:OBSCURA_MIGRATION_CONNECTION = $oldMigrationConnection
    if ($password) { $password.Dispose() }
    if ($confirmation) { $confirmation.Dispose() }
}
