#!/bin/bash

set -e

# Find dotnet path dynamically
DOTNET_PATH=$(command -v dotnet)
if [ -z "$DOTNET_PATH" ]; then
  >&2 echo "Error: dotnet command not found. Please ensure .NET runtime is installed and in PATH."
  exit 1
fi

# Wait for SQL Server to be ready
/usr/local/bin/wait-for-it.sh sql-server:1433 --timeout=60

# Apply database migrations
# Ensure dotnet-ef is installed globally for migrations
$DOTNET_PATH tool install --global dotnet-ef || true # Use || true to prevent script from exiting if already installed
export PATH="$PATH:/root/.dotnet/tools"
$DOTNET_PATH ef database update --project Inventory.API.csproj --connection "Server=sql-server;Database=InventoryDB;User=sa;Password=YourPassword123!;TrustServerCertificate=true"

# Start the application
exec $DOTNET_PATH Inventory.API.dll
