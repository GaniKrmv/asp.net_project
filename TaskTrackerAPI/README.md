# Task Tracker API - Microservice

A distributed task management system built with ASP.NET Core 8.0, demonstrating advanced C# features, clean architecture, and containerization.

## Features

### Block 1: Core Domain Model
- **BaseTask** abstract class with encapsulated properties (Id, Title, CreatedAt, IsCompleted)
- **BugReportTask** with SeverityLevel property
- **FeatureRequestTask** with EstimatedHours property
- Event-driven architecture using delegates and events (OnTaskCompleted)
- **TaskFilterService** with LINQ-based filtering for:
  - High severity incomplete bugs sorted by creation date
  - Total estimated hours for incomplete feature requests

### Block 2: Web API & Architecture
- RESTful API with three endpoints:
  - `GET /api/tasks` - Retrieve all tasks
  - `POST /api/tasks/bug` - Create a new bug report
  - `PUT /api/tasks/{id}/complete` - Complete a task (triggers event)
- Dependency Injection pattern with ITaskRepository
- Separation of concerns (Controllers, Services, Repositories, DTOs)
- In-memory repository implementation using ConcurrentDictionary

### Block 3: Integration Pattern
- Documented asynchronous integration pattern for NotificationService
- Recommendation for RabbitMQ/Azure Service Bus
- See [INTEGRATION_PATTERN.md](INTEGRATION_PATTERN.md) for details

### Containerization
- Multi-stage Dockerfile for optimized image size
- Docker Compose configuration for easy deployment
- Separate build and runtime stages

## Technology Stack

- .NET 8.0
- ASP.NET Core Web API
- C# 12 with modern features (Records, Pattern Matching)
- Docker & Docker Compose
- Swagger/OpenAPI for API documentation

## Getting Started

### Prerequisites
- .NET 8.0 SDK
- Docker Desktop (for containerization)

### Running Locally

```bash
cd TaskTrackerAPI
dotnet restore
dotnet run
```

The API will be available at:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001
- Swagger UI: http://localhost:5000/swagger

### Running with Docker

Build and run using Docker Compose:

```bash
cd TaskTrackerAPI
docker-compose up --build
```

The API will be available at http://localhost:5000

Or build and run manually:

```bash
docker build -t tasktracker-api .
docker run -p 5000:8080 tasktracker-api
```

## API Endpoints

### Get All Tasks
```http
GET /api/tasks
```

### Create Bug Report
```http
POST /api/tasks/bug
Content-Type: application/json

{
  "title": "Login button not working",
  "severityLevel": "High"
}
```

### Complete Task
```http
PUT /api/tasks/{id}/complete
```

## Project Structure

```
TaskTrackerAPI/
├── Controllers/
│   └── TasksController.cs       # API endpoints
├── Models/
│   ├── BaseTask.cs              # Abstract base class with events
│   ├── BugReportTask.cs         # Bug report implementation
│   └── FeatureRequestTask.cs    # Feature request implementation
├── DTOs/
│   ├── CreateBugReportDto.cs    # Request DTO
│   └── TaskResponseDto.cs       # Response DTO (Record)
├── Repositories/
│   ├── ITaskRepository.cs       # Repository interface
│   └── InMemoryTaskRepository.cs # In-memory implementation
├── Services/
│   └── TaskFilterService.cs     # Static LINQ filtering service
├── Dockerfile                    # Multi-stage Docker build
├── docker-compose.yml           # Docker Compose configuration
└── INTEGRATION_PATTERN.md       # Integration pattern documentation
```

## Modern C# Features Used

- **Records**: Used for DTOs (CreateBugReportDto, TaskResponseDto)
- **Pattern Matching**: Switch expressions in MapToDto method
- **Nullable Reference Types**: Proper null handling throughout
- **Expression-bodied Members**: Concise property and method definitions
- **LINQ**: Advanced querying in TaskFilterService
- **Events & Delegates**: Custom event handling for task completion
- **Dependency Injection**: Built-in ASP.NET Core DI container

## Architecture Highlights

- **Clean Architecture**: Separation of concerns with distinct layers
- **Repository Pattern**: Abstraction over data access
- **Dependency Injection**: Loose coupling between components
- **Event-Driven Design**: Decoupled notification mechanism
- **RESTful API Design**: Standard HTTP methods and status codes

## License

This project is created for educational purposes as part of a midterm assignment.
