# OMSApp — Order Management System

A learning web application for order management, built with **ASP.NET Core 8** using a layered architecture (Presentation → BLL → DAL). It allows users to register, log in, browse a product catalog, and place orders.

## Tech Stack

- **.NET 8 / ASP.NET Core**
- **ASP.NET Core MVC** — the main user-facing web interface
- **ASP.NET Core Web API** — an early-stage API layer (Swagger/Swashbuckle)
- **Entity Framework Core 8** + **SQL Server** — data access and migrations
- **ASP.NET Core Identity** — user registration, authentication, and authorization
- **AutoMapper** — mapping between entities and DTOs

## Project Architecture

The solution (`OMSApp.API.sln`) consists of four projects:

| Project | Purpose |
|---|---|
| `OMSApp.API.DAL` | Data Access Layer: entities (`Product`, `Order`, `OrderItem`, `ApplicationUser`), `AppDbContext`, repositories (`GenericRepository`, `ProductRepository`, `OrderRepository`), and EF Core migrations |
| `OMSApp.API.BLL` | Business Logic Layer: services (`ProductService`, `OrderService`, `CustomService`), DTOs (`ProductDto`, `OrderDto`), and AutoMapper profiles |
| `OMSApp.API.UI` | ASP.NET Core MVC application — the primary user interface (authentication, catalog, orders) |
| `OMASApp.API.WebAPI` | An early-stage REST API layer (ASP.NET Core Web API + Swagger); currently contains only the default `WeatherForecastController` scaffold |

Dependency flow between layers: `UI` → `BLL` → `DAL`, `WebAPI` → `BLL` → `DAL`.

## Data Model

- **Product** — an item for sale: name, price, stock quantity
- **Order** — a user's order with a status (`Pending`, `Confirmed`, `Shipped`, `Completed`, `Cancelled`)
- **OrderItem** — a single line item of an order (product, quantity, price locked in at order time)
- **ApplicationUser** — a user account (extends `IdentityUser`), holds a collection of orders

## Features (UI)

- User registration and login (`AccountController`)
- Browse the product catalog (`ProductsController`)
- Create, list, view details of, and delete orders (`OrdersController`)
- Home page and privacy policy page (`HomeController`)

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (LocalDB / Express / full edition)
- Visual Studio 2022 or any other preferred editor

## Getting Started

1. **Clone the repository:**

   ```bash
   git clone https://github.com/Leyla-Agabalayeva/OMSApp.MVC.API.git
   cd OMSApp.MVC.API
   ```

2. **Configure the database connection string.**

   In `OMSApp.API.UI/appsettings.Development.json` (or `appsettings.json`), set your own SQL Server connection string:

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=YOUR_SERVER;Database=OMSAppAPI;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;"
     }
   }
   ```

3. **Apply the database migrations:**

   ```bash
   dotnet ef database update --project OMSApp.API.DAL --startup-project OMSApp.API.UI
   ```

4. **Run the MVC application:**

   ```bash
   cd OMSApp.API.UI
   dotnet run
   ```

   The app will be available at the URL printed in the console (typically `https://localhost:xxxx`).

5. **(Optional) Run the Web API project:**

   ```bash
   cd OMASApp.API.WebAPI
   dotnet run
   ```

   Swagger UI will be available at `/swagger` in development mode.

## Repository Structure

```
OMSApp.MVC.API/
├── OMASApp.API.WebAPI/     # Web API (early stage, Swagger)
├── OMSApp.API.BLL/         # Business logic: services, DTOs, AutoMapper
├── OMSApp.API.DAL/         # Data access: entities, DbContext, repositories, migrations
├── OMSApp.API.UI/          # MVC application (main UI)
└── OMSApp.API.sln          # Solution file
```

## Roadmap

- Implement full REST endpoints in `OMASApp.API.WebAPI` (currently only a default controller)
- Add product editing/deletion and order status management
- Add unit and integration test coverage

## Author

[Leyla Agabalayeva](https://github.com/Leyla-Agabalayeva)
