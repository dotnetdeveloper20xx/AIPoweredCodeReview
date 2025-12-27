#!/bin/bash
# Sprint 1 Setup and Run Script (Bash)
# AI-Powered Code Review Analyzer

set -e

echo "============================================================"
echo "AI-Powered Code Review Analyzer - Sprint 1"
echo "Setup and Run Script"
echo "============================================================"
echo ""

# Check .NET SDK
echo "[1/5] Checking .NET SDK..."
if ! command -v dotnet &> /dev/null; then
    echo "ERROR: .NET SDK not found. Please install .NET 10.0 SDK"
    exit 1
fi
DOTNET_VERSION=$(dotnet --version)
echo "✓ .NET SDK $DOTNET_VERSION found"
echo ""

# Restore dependencies
echo "[2/5] Restoring NuGet packages..."
dotnet restore
echo "✓ Packages restored"
echo ""

# Build solution
echo "[3/5] Building solution..."
dotnet build --no-restore
echo "✓ Build successful"
echo ""

# Run tests
echo "[4/5] Running tests..."
dotnet test --no-build --verbosity quiet
echo "✓ All tests passed"
echo ""

# Start services
echo "[5/5] Starting services..."
echo ""
echo "Starting API and Dashboard..."
echo ""
echo "API will be available at:       https://localhost:5001"
echo "Swagger UI will be available at: https://localhost:5001/swagger"
echo "Dashboard will be available at:  https://localhost:5002"
echo ""
echo "Press Ctrl+C to stop all services"
echo ""

# Function to cleanup on exit
cleanup() {
    echo ""
    echo "Stopping services..."
    kill $API_PID $DASHBOARD_PID 2>/dev/null
    exit 0
}

trap cleanup SIGINT SIGTERM

# Start API in background
cd "$(dirname "$0")/../src/Api"
dotnet run &
API_PID=$!
echo "✓ API started (PID: $API_PID)"

# Wait for API to start
sleep 3

# Start Dashboard in background
cd "$(dirname "$0")/../src/Dashboard"
dotnet run &
DASHBOARD_PID=$!
echo "✓ Dashboard started (PID: $DASHBOARD_PID)"

echo ""
echo "✓ Services started!"
echo ""
echo "Setup complete! Visit https://localhost:5002 to access the dashboard"
echo ""

# Wait for processes
wait
