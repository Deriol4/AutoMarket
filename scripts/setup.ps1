# AutoMarket Backend Setup Script
# This script creates the complete .NET solution structure

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  AutoMarket Backend Setup Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Configuration
$rootPath = "D:\Joba\AutoMarket"
$srcPath = Join-Path $rootPath "src"
$servicesPath = Join-Path $srcPath "services"
$testPath = Join-Path $srcPath "test"
$solutionName = "AutoMarket"

# Check if .NET SDK is installed
Write-Host "Checking .NET SDK..." -ForegroundColor Yellow
try {
    $dotnetVersion = dotnet --version
    Write-Host "✓ .NET SDK found: $dotnetVersion" -ForegroundColor Green
} catch {
    Write-Host "✗ .NET SDK not found! Please install .NET SDK first." -ForegroundColor Red
    exit 1
}

# Create root directory if it doesn't exist
if (-not (Test-Path $rootPath)) {
    Write-Host "Creating root directory: $rootPath" -ForegroundColor Yellow
    New-Item -ItemType Directory -Path $rootPath -Force | Out-Null
}

# Navigate to root
Set-Location $rootPath

# Create main folder structure
Write-Host "`nCreating folder structure..." -ForegroundColor Yellow

$folders = @(
    "docs",
    "scripts",
    "src",
    "src\clients",
    "src\services",
    "src\test"
)

foreach ($folder in $folders) {
    $folderPath = Join-Path $rootPath $folder
    if (-not (Test-Path $folderPath)) {
        New-Item -ItemType Directory -Path $folderPath -Force | Out-Null
        Write-Host "✓ Created: $folder" -ForegroundColor Green
    } else {
        Write-Host "○ Exists: $folder" -ForegroundColor Gray
    }
}

# Navigate to src folder
Set-Location $srcPath

# Create .NET Solution
Write-Host "`nCreating .NET Solution..." -ForegroundColor Yellow
if (-not (Test-Path "$srcPath\$solutionName.sln")) {
    dotnet new sln -n $solutionName
    Write-Host "✓ Solution created: $solutionName.sln" -ForegroundColor Green
} else {
    Write-Host "○ Solution already exists: $solutionName.sln" -ForegroundColor Gray
}

# Create Domain Project
Write-Host "`nCreating Domain Layer..." -ForegroundColor Yellow
Set-Location $servicesPath

if (-not (Test-Path "$servicesPath\AutoMarket.Domain")) {
    dotnet new classlib -n AutoMarket.Domain -f net9.0
    Remove-Item "$servicesPath\AutoMarket.Domain\Class1.cs" -ErrorAction SilentlyContinue
    
    # Create Domain subfolders
    $domainFolders = @("Entities", "ValueObjects", "Enumerations", "Exceptions", "Common")
    foreach ($folder in $domainFolders) {
        New-Item -ItemType Directory -Path "$servicesPath\AutoMarket.Domain\$folder" -Force | Out-Null
    }
    
    Write-Host "✓ Domain project created" -ForegroundColor Green
} else {
    Write-Host "○ Domain project already exists" -ForegroundColor Gray
}

# Create Application Project
Write-Host "`nCreating Application Layer..." -ForegroundColor Yellow
if (-not (Test-Path "$servicesPath\AutoMarket.Application")) {
    dotnet new classlib -n AutoMarket.Application -f net9.0
    Remove-Item "$servicesPath\AutoMarket.Application\Class1.cs" -ErrorAction SilentlyContinue
    
    # Create Application subfolders
    $appFolders = @("Interfaces\Repositories", "Interfaces\Services", "UseCases\Products", "UseCases\Categories", "UseCases\Vehicles", "UseCases\Orders", "UseCases\Cart", "DTOs", "Exceptions")
    foreach ($folder in $appFolders) {
        New-Item -ItemType Directory -Path "$servicesPath\AutoMarket.Application\$folder" -Force | Out-Null
    }
    
    # Add reference to Domain
    dotnet add AutoMarket.Application reference AutoMarket.Domain
    
    Write-Host "✓ Application project created" -ForegroundColor Green
} else {
    Write-Host "○ Application project already exists" -ForegroundColor Gray
}

# Create Infrastructure Project
Write-Host "`nCreating Infrastructure Layer..." -ForegroundColor Yellow
if (-not (Test-Path "$servicesPath\AutoMarket.Infrastructure")) {
    dotnet new classlib -n AutoMarket.Infrastructure -f net9.0
    Remove-Item "$servicesPath\AutoMarket.Infrastructure\Class1.cs" -ErrorAction SilentlyContinue
    
    # Create Infrastructure subfolders
    $infraFolders = @("Persistence\Configurations", "Persistence\Repositories", "Persistence\Migrations", "Persistence\Seeders", "Services")
    foreach ($folder in $infraFolders) {
        New-Item -ItemType Directory -Path "$servicesPath\AutoMarket.Infrastructure\$folder" -Force | Out-Null
    }
    
    # Add references
    dotnet add AutoMarket.Infrastructure reference AutoMarket.Application
    dotnet add AutoMarket.Infrastructure reference AutoMarket.Domain
    
    # Add NuGet packages for EF Core
    Write-Host "  Installing EF Core packages..." -ForegroundColor Yellow
    dotnet add AutoMarket.Infrastructure package Microsoft.EntityFrameworkCore
    dotnet add AutoMarket.Infrastructure package Microsoft.EntityFrameworkCore.Design
    dotnet add AutoMarket.Infrastructure package Npgsql.EntityFrameworkCore.PostgreSQL
    
    Write-Host "✓ Infrastructure project created" -ForegroundColor Green
} else {
    Write-Host "○ Infrastructure project already exists" -ForegroundColor Gray
}

# Create API Project
Write-Host "`nCreating API Layer..." -ForegroundColor Yellow
if (-not (Test-Path "$servicesPath\AutoMarket.API")) {
    dotnet new webapi -n AutoMarket.API -f net9.0
    
    # Create API subfolders
    $apiFolders = @("Controllers", "Middleware", "Filters", "Extensions")
    foreach ($folder in $apiFolders) {
        New-Item -ItemType Directory -Path "$servicesPath\AutoMarket.API\$folder" -Force | Out-Null
    }
    
    # Add references
    dotnet add AutoMarket.API reference AutoMarket.Application
    dotnet add AutoMarket.API reference AutoMarket.Infrastructure
    dotnet add AutoMarket.API reference AutoMarket.Domain
    
    # Add NuGet packages
    Write-Host "  Installing API packages..." -ForegroundColor Yellow
    dotnet add AutoMarket.API package Microsoft.EntityFrameworkCore.Design
    dotnet add AutoMarket.API package Swashbuckle.AspNetCore
    
    Write-Host "✓ API project created" -ForegroundColor Green
} else {
    Write-Host "○ API project already exists" -ForegroundColor Gray
}

# Create Contracts Project
Write-Host "`nCreating Contracts Layer..." -ForegroundColor Yellow
if (-not (Test-Path "$servicesPath\AutoMarket.Contracts")) {
    dotnet new classlib -n AutoMarket.Contracts -f net9.0
    Remove-Item "$servicesPath\AutoMarket.Contracts\Class1.cs" -ErrorAction SilentlyContinue
    
    # Create Contracts subfolders
    $contractsFolders = @("Requests\Products", "Requests\Categories", "Requests\Vehicles", "Requests\Orders", "Requests\Cart", "Responses\Products", "Responses\Categories", "Responses\Vehicles", "Responses\Orders")
    foreach ($folder in $contractsFolders) {
        New-Item -ItemType Directory -Path "$servicesPath\AutoMarket.Contracts\$folder" -Force | Out-Null
    }
    
    Write-Host "✓ Contracts project created" -ForegroundColor Green
} else {
    Write-Host "○ Contracts project already exists" -ForegroundColor Gray
}

# Create Test Projects
Write-Host "`nCreating Test Projects..." -ForegroundColor Yellow
Set-Location $testPath

# Domain Tests
if (-not (Test-Path "$testPath\AutoMarket.Domain.Tests")) {
    dotnet new xunit -n AutoMarket.Domain.Tests -f net9.0
    dotnet add AutoMarket.Domain.Tests reference "$servicesPath\AutoMarket.Domain"
    
    # Create test subfolders
    $testFolders = @("Entities", "ValueObjects")
    foreach ($folder in $testFolders) {
        New-Item -ItemType Directory -Path "$testPath\AutoMarket.Domain.Tests\$folder" -Force | Out-Null
    }
    
    Write-Host "✓ Domain.Tests project created" -ForegroundColor Green
} else {
    Write-Host "○ Domain.Tests project already exists" -ForegroundColor Gray
}

# Application Tests
if (-not (Test-Path "$testPath\AutoMarket.Application.Tests")) {
    dotnet new xunit -n AutoMarket.Application.Tests -f net9.0
    dotnet add AutoMarket.Application.Tests reference "$servicesPath\AutoMarket.Application"
    dotnet add AutoMarket.Application.Tests reference "$servicesPath\AutoMarket.Domain"
    
    Write-Host "✓ Application.Tests project created" -ForegroundColor Green
} else {
    Write-Host "○ Application.Tests project already exists" -ForegroundColor Gray
}

# API Tests
if (-not (Test-Path "$testPath\AutoMarket.API.Tests")) {
    dotnet new xunit -n AutoMarket.API.Tests -f net9.0
    dotnet add AutoMarket.API.Tests reference "$servicesPath\AutoMarket.API"
    
    # Add testing packages
    dotnet add AutoMarket.API.Tests package Microsoft.AspNetCore.Mvc.Testing
    
    Write-Host "✓ API.Tests project created" -ForegroundColor Green
} else {
    Write-Host "○ API.Tests project already exists" -ForegroundColor Gray
}

# Add all projects to solution
Write-Host "`nAdding projects to solution..." -ForegroundColor Yellow
Set-Location $srcPath

dotnet sln add services\AutoMarket.Domain\AutoMarket.Domain.csproj
dotnet sln add services\AutoMarket.Application\AutoMarket.Application.csproj
dotnet sln add services\AutoMarket.Infrastructure\AutoMarket.Infrastructure.csproj
dotnet sln add services\AutoMarket.API\AutoMarket.API.csproj
dotnet sln add services\AutoMarket.Contracts\AutoMarket.Contracts.csproj
dotnet sln add test\AutoMarket.Domain.Tests\AutoMarket.Domain.Tests.csproj
dotnet sln add test\AutoMarket.Application.Tests\AutoMarket.Application.Tests.csproj
dotnet sln add test\AutoMarket.API.Tests\AutoMarket.API.Tests.csproj

Write-Host "✓ All projects added to solution" -ForegroundColor Green

# Build solution to verify everything works
Write-Host "`nBuilding solution..." -ForegroundColor Yellow
dotnet build

if ($LASTEXITCODE -eq 0) {
    Write-Host "✓ Solution built successfully!" -ForegroundColor Green
} else {
    Write-Host "✗ Build failed! Please check errors above." -ForegroundColor Red
}

# Summary
Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "  Setup Complete!" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Project structure created at: $rootPath" -ForegroundColor Green
Write-Host "Solution file: $srcPath\$solutionName.sln" -ForegroundColor Green
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "1. Open solution in Visual Studio or VS Code" -ForegroundColor White
Write-Host "2. Add Domain entities (Artifact 3)" -ForegroundColor White
Write-Host "3. Configure EF Core DbContext" -ForegroundColor White
Write-Host "4. Run first migration" -ForegroundColor White
Write-Host ""
Write-Host "To open in VS Code:" -ForegroundColor Yellow
Write-Host "  cd $rootPath" -ForegroundColor White
Write-Host "  code ." -ForegroundColor White
Write-Host ""
Write-Host "To open solution file:" -ForegroundColor Yellow
Write-Host "  cd $srcPath" -ForegroundColor White
Write-Host "  start $solutionName.sln" -ForegroundColor White
Write-Host ""