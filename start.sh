#!/bin/bash

echo "Starting Kafka & CAP Examples..."
echo ""

echo "1. Starting Docker Compose..."
docker-compose up -d

echo ""
echo "Waiting for services to start..."
sleep 15

echo ""
echo "2. Running Basic Kafka Example..."
dotnet run --project KafkaBasicExample/KafkaBasicExample.csproj &
KAFKA_PID=$!

echo ""
echo "3. Running CAP Example (press Ctrl+C to stop)..."
dotnet run --project CapExample/CapExample.csproj

# Cleanup
kill $KAFKA_PID 2>/dev/null || true
