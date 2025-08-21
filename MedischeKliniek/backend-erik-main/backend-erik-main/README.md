# ITM (Information Technology Management) Backend

A .NET Core API for managing healthcare user data, authentication, and health metrics.

## Features

- User Authentication & Authorization
- Session Management
- Health Data Management (BMI, Blood Pressure)
- Role-based Access Control (Patients, Medical Professionals)

## Tech Stack

- .NET 8.0
- Entity Framework Core
- SQL Server
- xUnit for Testing

## Getting Started

### Prerequisites

- .NET 8.0 SDK
- SQL Server
- Visual Studio Code or Visual Studio 2022

### Installation

1. **Clone the repository:**
    ```bash
    git clone <repository-url>
    cd ITM
    ```
2. **Update the connection string in `appsettings.json`.**
3. **Install the dependencies.**
    ```bash
    dotnet restore
    ```
4. **Run Database migrations:**
    ```bash
    dotnet ef database update
    ```
5. **Start the application:**
    ```bash
    dotnet watch run
    ```

## API Endpoints

### Authentication

- **POST /api/account/login** - User login
- **POST /api/account/register** - User registration
- **POST /api/account/check-session** - Validate session

### Health Data

- **GET /api/health-overview/vitals** - Get user health data

## Testing

The project uses xUnit for testing. To run tests:
```bash
dotnet test
```
Or for specific test types:
```bash
dotnet test --filter "Category=Unit"
dotnet test --filter "Category=Integration"
dotnet test --filter "Category=E2E"
```

## Project Structure

- **Controllers/** - API endpoints
- **Models/** - Data models
- **Services/** - Business logic
- **Repository/** - Data access
- **Interfaces/** - Service contracts
- **Dtos/** - Data transfer objects
- **ITM.Tests/** - Test projects

## Contributing

1. **Create a new branch.**
2. **Make your changes.**
3. **Write or update tests.**
4. **Create a pull request.**