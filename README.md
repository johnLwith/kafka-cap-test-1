# Kafka & .NET CAP Examples

## Start Docker Compose

**Uses KRaft mode (no Zookeeper required!)**

```bash
docker-compose up -d
```

## Why No Zookeeper?

This example uses **Kafka 4.1.1 with KRaft mode**, which:
- Removes Zookeeper dependency completely
- Simplifies deployment and operations
- Provides better performance and reliability
- Uses internal quorum for cluster coordination

## Services

- **MySQL**: localhost:3306 (user: capuser, pass: cappass)
- **Kafka**: localhost:9092 (KRaft mode - no Zookeeper!)

## Kafka UI (Optional)

If you want a web UI for Kafka, try:
```bash
docker run -d --name kafka-ui --network kafka-cap-test-1_default \
  -p 8080:8080 \
  -e KAFKA_CLUSTERS_0_NAME=local \
  -e KAFKA_CLUSTERS_0_BOOTSTRAPSERVERS=kafka:9092 \
  provectuslabs/kafka-ui:latest
```

## Example 1: Basic Kafka

**Run:**
```bash
dotnet run --project KafkaBasicExample/KafkaBasicExample.csproj
```

This shows:
- Producer sends messages to `test-topic`
- Consumer receives messages from `test-topic`

## Example 2: CAP with Kafka

**Run:**
```bash
dotnet run --project CapExample/CapExample.csproj
```

**Test CAP API:**
```bash
# Create an order (triggers both EmailService and InventoryService subscribers)
curl -X POST http://localhost:5000/api/orders \
  -H "Content-Type: application/json" \
  -d '{"customerName": "John Doe", "totalAmount": 99.99}'

# Check Swagger UI
open http://localhost:5000/swagger
```

**CAP Features Demonstrated:**
- Event publishing with transaction support
- Multiple subscribers with different consumer groups
- Automatic message persistence to MySQL
- Retry logic and dead letter queues

## Services

- **Kafka UI**: http://localhost:8080
- **MySQL**: localhost:3306 (user: capuser, pass: cappass)
- **Kafka**: localhost:9092

## Project Structure

- `KafkaBasicExample/` - Basic Kafka producer/consumer
- `CapExample/` - CAP event bus with Kafka

## Key Concepts

**Basic Kafka**: Direct producer/consumer pattern
**CAP**: Event bus with transaction support, message storage, and automatic retries

## CAP Subscriber Groups

Each CAP subscriber must have a unique group name to avoid conflicts:
- `EmailService`: Group = "email-service"
- `InventoryService`: Group = "inventory-service"

This ensures both services receive the same events independently.
