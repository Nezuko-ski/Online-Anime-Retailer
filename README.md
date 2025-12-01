# GoAnime - Anime Marketplace

GoAnime is a .NET 9.0 web application for browsing, purchasing, and managing anime products. Built with ASP.NET Core MVC and Entity Framework Core, it provides a complete e-commerce experience with user authentication, shopping cart, and PayPal integration.

## Features

*   **Anime Catalog:** Browse anime with details including studio, producer, genre, voice actors, and pricing.
*   **Search & Filter:** Filter anime by genre, studio, or search by name.
*   **Shopping Cart:** Add/remove items with session-based cart management.
*   **User Authentication:** ASP.NET Core Identity with role-based access (Admin/User).
*   **Admin Panel:** Administrators can create, edit, and manage anime entries.
*   **Order Management:** Complete order processing with order history tracking.
*   **PayPal Integration:** Secure checkout via PayPal payment gateway.
*   **Responsive Design:** Bootstrap-based UI with custom styling.

## Project Structure

```
/GoAnime/
├── GoAnime/                      # Web layer (MVC)
│   ├── Controllers/              # MVC Controllers
│   ├── Views/                    # Razor Views
│   ├── ViewComponents/           # Reusable view components
│   ├── wwwroot/                  # Static files (CSS, JS, images)
│   ├── Program.cs                # Application entry point
│   └── Startup.cs                # Service configuration
│
├── GoAnime.Core/                 # Business logic layer
│   ├── Services/                 # Business services
│   ├── Interfaces/               # Service interfaces
│   ├── ViewModels/               # View models and DTOs
│   └── CartFunctionality/        # Shopping cart logic
│
├── GoAnime.Domain/               # Domain layer
│   ├── Models/                   # Domain entities
│   ├── Interfaces/               # Domain interfaces
│   └── Enums/                    # Enumerations
│
├── GoAnime.Infrastructure/       # Data access layer
│   ├── Repository/               # Repository implementations
│   ├── IRepository/              # Repository interfaces
│   ├── Migrations/               # EF Core migrations
│   ├── AnimeDbContext.cs         # Database context
│   └── AnimeDbInitializer.cs     # Database seeder
│
├── tests/
│   └── GoAnime.Tests/            # Unit & integration tests
│
├── GoAnime.sln
└── GoAnimeDbScripts.sql          # Database setup scripts
```

## Building and Running

### Prerequisites

*   [.NET 9 SDK](https://dotnet.microsoft.com/download)
*   [SQL Server](https://www.microsoft.com/en-us/sql-server) (LocalDB or full instance)

### Configuration

1.  Update the connection string in `GoAnime/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnectionString": "Data Source=.;Initial Catalog=goanime-db;Integrated Security=True;Pooling=False;TrustServerCertificate=True"
  }
}
```

2.  Configure PayPal credentials (optional, for checkout):

```json
{
  "PayPal": {
    "ClientId": "your-client-id",
    "ClientSecret": "your-client-secret"
  }
}
```

### Build

```bash
dotnet build
```

### Database Setup

Apply Entity Framework migrations:

```bash
dotnet ef database update --project GoAnime.Infrastructure --startup-project GoAnime
```

Or run the provided SQL script:

```bash
sqlcmd -S (localdb)\mssqllocaldb -i GoAnimeDbScripts.sql
```

### Run

```bash
dotnet run --project GoAnime/GoAnime.csproj
```


## Testing

To run the unit tests:

```bash
dotnet test tests/GoAnime.Tests/GoAnime.Tests.csproj
```

### Code Coverage

GoAnime uses [Coverlet](https://github.com/coverlet-coverage/coverlet) for code coverage collection.

#### Generate Coverage Data

```bash
dotnet test tests/GoAnime.Tests/GoAnime.Tests.csproj --collect "XPlat Code Coverage"
```

#### Install ReportGenerator

```bash
dotnet tool install -g dotnet-reportgenerator-globaltool
```

#### Generate HTML Report

```bash
cd tests/GoAnime.Tests/TestResults/<guid>/
reportgenerator -reports:coverage.cobertura.xml -reportTypes:Html -targetDir:.
```

Open `index.html` in your browser to view the coverage report.

## Technologies

*   **Framework:** .NET 9.0, ASP.NET Core MVC
*   **ORM:** Entity Framework Core
*   **Database:** SQL Server
*   **Authentication:** ASP.NET Core Identity
*   **Testing:** xUnit, Moq, EF Core InMemory
*   **UI:** Bootstrap, Razor Views
*   **Payments:** PayPal SDK

