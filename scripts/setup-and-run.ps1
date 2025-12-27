# Sprint 1 Setup and Run Script (PowerShell)
# AI-Powered Code Review Analyzer

Write-Host "=" * 60 -ForegroundColor Cyan
Write-Host "AI-Powered Code Review Analyzer - Sprint 1" -ForegroundColor Cyan
Write-Host "Setup and Run Script" -ForegroundColor Cyan
Write-Host "=" * 60 -ForegroundColor Cyan
Write-Host ""

# Check .NET SDK
Write-Host "[1/5] Checking .NET SDK..." -ForegroundColor Yellow
$dotnetVersion = dotnet --version
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: .NET SDK not found. Please install .NET 10.0 SDK" -ForegroundColor Red
    exit 1
}
Write-Host "✓ .NET SDK $dotnetVersion found" -ForegroundColor Green
Write-Host ""

# Restore dependencies
Write-Host "[2/5] Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Failed to restore packages" -ForegroundColor Red
    exit 1
}
Write-Host "✓ Packages restored" -ForegroundColor Green
Write-Host ""

# Build solution
Write-Host "[3/5] Building solution..." -ForegroundColor Yellow
dotnet build --no-restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Build failed" -ForegroundColor Red
    exit 1
}
Write-Host "✓ Build successful" -ForegroundColor Green
Write-Host ""

# Run tests
Write-Host "[4/5] Running tests..." -ForegroundColor Yellow
dotnet test --no-build --verbosity quiet
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Tests failed" -ForegroundColor Red
    exit 1
}
Write-Host "✓ All tests passed" -ForegroundColor Green
Write-Host ""

# Start services
Write-Host "[5/5] Starting services..." -ForegroundColor Yellow
Write-Host ""
Write-Host "Starting API and Dashboard in separate windows..." -ForegroundColor Cyan
Write-Host ""
Write-Host "API will be available at:       https://localhost:5001" -ForegroundColor White
Write-Host "Swagger UI will be available at: https://localhost:5001/swagger" -ForegroundColor White
Write-Host "Dashboard will be available at:  https://localhost:5002" -ForegroundColor White
Write-Host ""
Write-Host "Press Ctrl+C in each window to stop the services" -ForegroundColor Yellow
Write-Host ""

# Start API in new window
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\..\src\Api'; Write-Host 'Starting API...' -ForegroundColor Green; dotnet run"

# Wait a bit for API to start
Start-Sleep -Seconds 3

# Start Dashboard in new window
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\..\src\Dashboard'; Write-Host 'Starting Dashboard...' -ForegroundColor Green; dotnet run"

Write-Host "✓ Services started in separate windows" -ForegroundColor Green
Write-Host ""
Write-Host "Setup complete! Visit https://localhost:5002 to access the dashboard" -ForegroundColor Cyan
Write-Host ""
