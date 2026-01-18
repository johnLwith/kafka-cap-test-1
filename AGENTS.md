# AGENTS.md - Coding Guidelines for Kafka CAP Test Repository

This document provides essential information for agentic coding assistants working in this repository.

## Project Overview

This repository contains .NET examples demonstrating:
- **Kafka Basic Example**: Direct producer/consumer using Confluent.Kafka
- **CAP Example**: Event-driven architecture using DotNetCore.CAP with Kafka and MySQL
- **Docker Infrastructure**: Kafka (KRaft mode), MySQL, and optional Kafka UI

## Build Commands

### Build All Projects
```bash
dotnet build kafka-cap-test-1.sln
```

### Build Specific Projects
```bash
# Basic Kafka example
dotnet build KafkaBasicExample/KafkaBasicExample.csproj

# CAP web API example
dotnet build CapExample/CapExample.csproj
```

### Clean Build
```bash
dotnet clean kafka-cap-test-1.sln
dotnet build kafka-cap-test-1.sln --no-incremental
```

### Restore Dependencies
```bash
dotnet restore kafka-cap-test-1.sln
```

## Run Commands

### Start Infrastructure
```bash
# Start Kafka and MySQL
docker-compose up -d

# Check services
docker ps
```

### Run Kafka Basic Example
```bash
dotnet run --project KafkaBasicExample/KafkaBasicExample.csproj
```

### Run CAP Web API
```bash
dotnet run --project CapExample/CapExample.csproj
```

### Test CAP API
```bash
# Create order and trigger events
curl -X POST http://localhost:5000/api/orders \
  -H "Content-Type: application/json" \
  -d '{"customerName": "Test User", "totalAmount": 99.99}'
```

## Test Commands

### Unit Tests (When Available)
```bash
# Run all tests in solution
dotnet test kafka-cap-test-1.sln

# Run tests with detailed output
dotnet test kafka-cap-test-1.sln --verbosity normal

# Run single test method (when tests exist)
dotnet test kafka-cap-test-1.sln --filter "TestMethodName"

# Run tests in specific project
dotnet test Tests/Tests.csproj --filter "TestClass.TestMethod"
```

### Integration Tests
```bash
# Start dependencies
docker-compose up -d

# Run integration tests
dotnet test Tests/Tests.csproj --filter "Category=Integration"
```

## Lint and Format Commands

### Code Formatting (No Specific Tool Configured)
```bash
# Format all code (requires dotnet-format tool)
dotnet format kafka-cap-test-1.sln

# Format specific file
dotnet format KafkaBasicExample/Program.cs

# Check formatting without changes
dotnet format --verify-no-changes kafka-cap-test-1.sln
```

### Style Analysis
```bash
# Use built-in analyzers (configure in .csproj files)
dotnet build kafka-cap-test-1.sln --verbosity normal
```

## Code Style Guidelines

### Project Structure
```
├── KafkaBasicExample/           # Console app for basic Kafka operations
├── CapExample/                  # ASP.NET Core Web API with CAP
│   ├── Controllers/            # Web API controllers
│   ├── CapServices.cs          # CAP event subscribers
│   ├── OrderCreatedEvent.cs    # Event models
│   └── Program.cs              # Application entry point
├── docker-compose.yml          # Infrastructure setup
└── README.md                   # Documentation
```

### C# Language Features
- **Target Framework**: .NET 9.0 (use latest LTS)
- **Nullable Reference Types**: Enabled (`<Nullable>enable</Nullable>`)
- **Implicit Usings**: Enabled (`<ImplicitUsings>enable</ImplicitUsings>`)
- **Top-level Statements**: Allowed for simple console apps
- **File-scoped Namespaces**: Preferred for brevity

### Naming Conventions

#### Classes and Types
```csharp
// PascalCase for all types
public class OrderCreatedEvent        // Event models
public class OrdersController         // Controllers
public class EmailService            // Services
public class CreateOrderRequest      // DTOs/Requests
```

#### Methods and Properties
```csharp
// PascalCase for public members
public async Task<IActionResult> CreateOrder(CreateOrderRequest request)
public string CustomerName { get; set; }
public decimal TotalAmount { get; set; }

// camelCase for parameters and locals
private readonly ICapPublisher _capPublisher;  // Private fields: _camelCase
```

#### Constants and Enums
```csharp
// PascalCase with UPPER_CASE for constants
private const string DEFAULT_TOPIC = "order.created";

// PascalCase for enum values
public enum OrderStatus
{
    Pending,
    Confirmed,
    Cancelled
}
```

### Import Organization
```csharp
// 1. System namespaces first (alphabetically)
using System;
using System.Threading.Tasks;

// 2. Third-party libraries (alphabetically)
using Confluent.Kafka;
using DotNetCore.CAP;

// 3. Framework-specific (alphabetically)
using Microsoft.AspNetCore.Mvc;

// 4. Project namespaces (avoid if using file-scoped namespaces)
// using CapExample;  // Not needed with file-scoped namespaces
```

### Code Formatting

#### Bracing Style
```csharp
// Allman style (braces on new lines)
public class EmailService : ICapSubscribe
{
    [CapSubscribe("order.created", Group = "email-service")]
    public void HandleOrderCreated(OrderCreatedEvent orderEvent)
    {
        Console.WriteLine($"[EmailService] Order {orderEvent.OrderId} created");
    }
}
```

#### Object Initialization
```csharp
// Object initializers for simple objects
var config = new ProducerConfig
{
    BootstrapServers = bootstrapServers,
    ClientId = "kafka-basic-producer"
};

// Constructor with parameters for complex objects
var orderEvent = new OrderCreatedEvent
{
    OrderId = new Random().Next(1000, 9999),
    CustomerName = request.CustomerName,
    TotalAmount = request.TotalAmount,
    CreatedAt = DateTime.Now
};
```

#### String Interpolation
```csharp
// Use string interpolation for readable strings
Console.WriteLine($"[EmailService] Order {orderEvent.OrderId} created for {orderEvent.CustomerName}");

// Avoid concatenation
// Console.WriteLine("[EmailService] Order " + orderEvent.OrderId + " created for " + orderEvent.CustomerName);
```

### Error Handling

#### Exception Handling
```csharp
// Use specific exception types when possible
try
{
    await producer.ProduceAsync(topic, kafkaMessage);
}
catch (ProduceException<Null, string> ex)
{
    Console.WriteLine($"Failed to produce message: {ex.Error.Reason}");
    // Handle Kafka-specific errors
}
catch (Exception ex)
{
    Console.WriteLine($"Unexpected error: {ex.Message}");
    // Log and handle general errors
}
```

#### Async/Await Patterns
```csharp
// Always use async/await for async operations
public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
{
    // Async operation
    await _capPublisher.PublishAsync("order.created", orderEvent);

    // Return synchronously
    return Ok(new { Message = "Order created", OrderId = orderEvent.OrderId });
}
```

### ASP.NET Core Patterns

#### Controller Structure
```csharp
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly ICapPublisher _capPublisher;

    public OrdersController(ICapPublisher capPublisher)
    {
        _capPublisher = capPublisher;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        // Implementation
    }
}
```

#### Dependency Injection
```csharp
// Register services in Program.cs
builder.Services.AddScoped<CapExample.EmailService>();
builder.Services.AddScoped<CapExample.InventoryService>();

// Constructor injection
public OrdersController(ICapPublisher capPublisher)
{
    _capPublisher = capPublisher;
}
```

### CAP (DotNetCore.CAP) Patterns

#### Event Publishing
```csharp
// Use descriptive event names
await _capPublisher.PublishAsync("order.created", orderEvent);

// Use strongly-typed events
public class OrderCreatedEvent
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

#### Event Subscription
```csharp
// Each subscriber needs unique group name
[CapSubscribe("order.created", Group = "email-service")]
public void HandleOrderCreated(OrderCreatedEvent orderEvent)

[CapSubscribe("order.created", Group = "inventory-service")]
public void UpdateInventory(OrderCreatedEvent orderEvent)
```

### Docker and Infrastructure

#### Docker Compose
```yaml
# Use specific image versions for reproducibility
services:
  kafka:
    image: docker.1ms.run/apache/kafka:4.1.1

  mysql:
    image: docker.1ms.run/mysql:8.4.7
```

#### Environment Variables
```csharp
// Use configuration for environment-specific values
var bootstrapServers = "localhost:9092";  // Could be from config
var connectionString = "Server=localhost;Port=3306;Database=capdb;User=capuser;Password=cappass";
```

### File Organization

#### Project Files
- **Program.cs**: Application entry point and DI configuration
- **Controllers/**: Web API controllers (CAP example only)
- **CapServices.cs**: CAP event subscribers
- **OrderCreatedEvent.cs**: Event models
- ***.csproj**: Project configuration

#### Directory Structure
```
CapExample/
├── Controllers/
│   └── OrdersController.cs
├── CapServices.cs
├── OrderCreatedEvent.cs
└── Program.cs

KafkaBasicExample/
└── Program.cs
```

### Comments and Documentation

#### XML Documentation
```csharp
/// <summary>
/// Handles order creation and publishes events to CAP
/// </summary>
[HttpPost]
public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
{
    // Implementation
}
```

#### Inline Comments
```csharp
// Explain complex business logic
var orderId = new Random().Next(1000, 9999); // Simple ID generation for demo

// Document side effects
await _capPublisher.PublishAsync("order.created", orderEvent); // Triggers EmailService and InventoryService
```

### Security Considerations

#### Secrets Management
```csharp
// Never hardcode credentials in source code
// Use configuration or environment variables
var connectionString = builder.Configuration.GetConnectionString("MySql");

// Avoid logging sensitive data
Console.WriteLine($"Order {orderEvent.OrderId} created"); // OK
// Console.WriteLine($"Order {orderEvent.OrderId} with credit card {cardNumber}"); // BAD
```

#### Input Validation
```csharp
// Validate inputs in controllers
if (string.IsNullOrWhiteSpace(request.CustomerName))
{
    return BadRequest("Customer name is required");
}
```

### Performance Guidelines

#### Resource Management
```csharp
// Always dispose of Kafka clients
using var producer = new ProducerBuilder<Null, string>(config).Build();
using var consumer = new ConsumerBuilder<Null, string>(config).Build();
```

#### Async Operations
```csharp
// Use async/await for I/O operations
await producer.ProduceAsync(topic, kafkaMessage);
await _capPublisher.PublishAsync("order.created", orderEvent);
```

## Development Workflow

### Adding New Features
1. **Create branch**: `git checkout -b feature/new-feature`
2. **Write tests first** (when applicable)
3. **Implement feature** following style guidelines
4. **Build and test**: `dotnet build && dotnet test`
5. **Format code**: `dotnet format` (if available)
6. **Commit**: `git commit -m "Add new feature"`

### Code Review Checklist
- [ ] Code compiles without warnings
- [ ] Naming follows conventions
- [ ] Proper error handling
- [ ] Resources properly disposed
- [ ] Tests pass (when available)
- [ ] Documentation updated

## Tools and Dependencies

### Required Tools
- **.NET 9.0 SDK**: `dotnet --version` should show 9.x.x
- **Docker Desktop**: For running Kafka and MySQL
- **Git**: For version control

### Package Versions
```xml
<!-- Kafka -->
<PackageReference Include="Confluent.Kafka" Version="2.6.1" />

<!-- CAP -->
<PackageReference Include="DotNetCore.CAP" Version="8.3.2" />
<PackageReference Include="DotNetCore.CAP.Kafka" Version="8.3.2" />
<PackageReference Include="DotNetCore.CAP.MySql" Version="8.3.2" />

<!-- Web API -->
<PackageReference Include="Swashbuckle.AspNetCore" Version="6.8.1" />
```

### Docker Images
- **apache/kafka:4.1.1**: Kafka with KRaft mode
- **mysql:8.4.7**: MySQL database
- **provectuslabs/kafka-ui:latest**: Optional Kafka UI (not always required)

## Troubleshooting

### Common Issues

#### Kafka Connection Issues
```bash
# Check if Kafka is running
docker ps | grep kafka

# Check Kafka logs
docker logs kafka

# Test connection
docker exec kafka kafka-topics.sh --bootstrap-server localhost:9092 --list
```

#### MySQL Connection Issues
```bash
# Check MySQL
docker ps | grep mysql

# Test connection
docker exec mysql mysql -u capuser -pcappass capdb -e "SELECT 1"
```

#### Build Errors
```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build

# Check for missing packages
dotnet list package --outdated
```

### Port Conflicts
- **Kafka**: 9092, 9093
- **MySQL**: 3306
- **CAP API**: 5000
- **Kafka UI**: 8080

Use `lsof -i :PORT` to check port usage.

## Contributing

1. Follow the coding guidelines in this document
2. Write clear commit messages
3. Test your changes thoroughly
4. Update documentation as needed
5. Ensure all builds pass before submitting PRs

---

*This document should be updated when new tools, patterns, or guidelines are adopted in the project.*