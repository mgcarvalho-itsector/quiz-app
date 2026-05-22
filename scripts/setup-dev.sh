#!/bin/bash
set -e

echo "Installing .NET tools..."
dotnet tool install --global dotnet-ef 2>/dev/null || dotnet tool update --global dotnet-ef

echo "Setup complete!"
echo "dotnet-ef version: $(dotnet ef --version)"
