#Requires -Version 5.0

param(
    [string]$Version = "v1_2"
)

Set-Location -Path ..\

$providers = @("MySql", "Oracle", "PostgreSql", "Sqlite", "SqlServer")

# Starting Db Containers
Write-Host "Starting Db containers..."
docker-compose -f .\docker-compose.migrations.yml up  -d

# Waiting for services to be ready
Write-Host "Waiting Db containers to be ready..."
Start-Sleep -Seconds 15

Write-Host "Adding Migration..."

foreach ($provider in $providers) {
    $projectPath = "src\OpenSettings.Migrations.$provider"
    $outputPath = "Data/Migrations/OpenSettings/OpenSettingsDb"

    Write-Host "Running migration for $provider..."
    dotnet ef migrations add OpenSettingsDbMigration_$Version `
        --project $projectPath `
        --startup-project src\OpenSettings.Api `
        -c OpenSettingsDbContext `
        -o $outputPath `
        -v
}

Write-Host "Migrations added successfully!"

docker-compose -f .\docker-compose.migrations.yml down

Set-Location -Path .\scripts\