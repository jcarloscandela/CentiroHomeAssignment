# Centiro Home Assignment - Order Management System

## Overview
A full-stack order management application with .NET 10 Web API backend and Angular 21 frontend. The application loads order data from CSV files into an in-memory database and provides a modern SPA interface for managing orders.

## Features
- View all orders with customer information and totals
- View detailed order information
- Create, edit, and delete orders
- Search and filter orders
- Responsive design for all devices

## Technology Stack

### Backend
- .NET 10.0 with ASP.NET Core
- Entity Framework Core (In-Memory Database)
- Clean Architecture (Domain, Application, Infrastructure, API)
- CsvHelper for CSV parsing
- Global exception handling middleware
- MSTest with Moq for unit testing

### Frontend
- Angular 21
- TypeScript
- Standalone components
- Reactive Forms
- Signal-based state management

## Architecture

The solution follows Clean Architecture with clear separation of concerns:

```
Frontend (Angular 21)
        ↓ HTTP
API Layer → Application Layer → Infrastructure Layer → Domain Layer
```

**Layers:**
- **Domain**: Core entities (Order, OrderLine) and business rules
- **Application**: Business logic, DTOs, validation, and service interfaces
- **Infrastructure**: Data access, CSV loading, and EF Core implementation
- **API**: REST controllers and middleware
- **Frontend**: Angular SPA with components and services

## Getting Started

### Prerequisites
- .NET 10.0 SDK
- Node.js 18+ and npm

### Running the Application

**1. Start the Backend:**
```bash
cd CentiroHomeAssignment.API
dotnet run
# API runs on http://localhost:5000
```

**2. Start the Frontend (new terminal):**
```bash
cd CentiroHomeAssignment.Frontend
npm install  # First time only
ng serve
# Frontend runs on http://localhost:4200
```

**3. Open browser:** Navigate to `http://localhost:4200`

### Running Tests
```bash
dotnet test
```

## Project Structure

```
CentiroHomeAssignment/
├── CentiroHomeAssignment.Domain/           # Entities and interfaces
├── CentiroHomeAssignment.Application/      # Business logic, DTOs, validation
├── CentiroHomeAssignment.Infrastructure/   # Data access, CSV loading
├── CentiroHomeAssignment.API/              # REST API and middleware
├── CentiroHomeAssignment.Frontend/         # Angular 21 SPA
└── CentiroHomeAssignment.Tests/            # Unit and integration tests
```

## Key Design Decisions

- **Clean Architecture**: Domain-centric design with dependency inversion
- **DTO Mapping in Application Layer**: Services return DTOs, not entities
- **Global Exception Handling**: Centralized middleware for error handling
- **Repository Pattern**: Abstracts data access from business logic
- **Angular SPA**: Modern frontend with TypeScript and reactive patterns
- **In-Memory Database**: Fast development and testing without external dependencies

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/Orders` | Get all orders |
| GET | `/api/Orders/{orderNumber}` | Get specific order |
| GET | `/api/Orders/customer/{customerNumber}` | Get customer orders |
| POST | `/api/Orders` | Create new order |
| PUT | `/api/Orders/{orderNumber}` | Update order |
| DELETE | `/api/Orders/{orderNumber}` | Delete order |

## License
This is a home assignment project for evaluation purposes.
