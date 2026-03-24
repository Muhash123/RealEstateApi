`# Real Estate CRUD API (ASP.NET Core & Dapper)

A high-performance asynchronous Web API built with **.NET 9**, **Dapper (Micro-ORM)**, and **PostgreSQL**. This project demonstrates the **Repository Pattern** and handles **One-to-Many** database relationships (Properties & Maintenance Logs).

## 🚀 Features
* **Generic Repository:** Reusable CRUD logic for basic table operations.
* **Dapper Multi-Mapping:** Efficiently handles One-to-Many joins into nested C# objects.
* **PostgreSQL Integration:** Optimized for Linux-based database environments.
* **Swagger UI:** Visual interface for testing API endpoints.

---

## 🛠️ Tech Stack
* **Framework:** ASP.NET Core 9.0
* **ORM:** Dapper
* **Database:** PostgreSQL
* **Driver:** Npgsql
* **Documentation:** Swashbuckle (Swagger)

---

## 📋 Database Schema
The app uses two related tables:
1. **Properties**: Stores real estate listing details.
2. **Maintenance_Logs**: Stores service history linked to a property (`One-to-Many`).

```sql
CREATE TABLE properties (
    id SERIAL PRIMARY KEY,
    title VARCHAR(255),
    price DECIMAL(15, 2),
    address VARCHAR(500)
);

CREATE TABLE maintenance_logs (
    id SERIAL PRIMARY KEY,
    description TEXT,
    service_date DATE DEFAULT CURRENT_DATE,
    cost DECIMAL(10, 2),
    property_id INT REFERENCES properties(id) ON DELETE CASCADE
);

##📋 Dependencies & PackagesThis project leverages the following NuGet packages to handle data access, database connectivity, and API documentation:PackageVersionPurposeNpgsql10.0.xThe open-source ADO.NET data provider for PostgreSQL.Dapper2.1.xA high-performance Micro-ORM used for mapping SQL queries to C# objects.Swashbuckle.AspNetCore7.2.0Swagger tools for documenting APIs built on ASP.NET Core.Microsoft.AspNetCore.OpenApi9.0.xProvides built-in support for OpenAPI (Swagger) in .NET 9.🔗 Project Resources & LinksSource Code: https://github.com/Muhash123/RealEstateApiFramework Documentation: ASP.NET Core DocsDatabase Engine: PostgreSQL Official SiteORM Documentation: Dapper Tutorial🛠 How to Install DependenciesIf you are setting this up on a new Linux environment, you can install all required dependencies by running the following commands in your terminal:Bash# Add PostgreSQL Driver
dotnet add package Npgsql

# Add Dapper Micro-ORM
dotnet add package Dapper

# Add Swagger UI Support
dotnet add package Swashbuckle.AspNetCore --version 7.2.0
🏗 Architecture OverviewThe project follows a decoupled architecture to ensure the API layer is not tightly bound to the database logic.Controller Layer: Handles HTTP requests and returns JSON.Repository Layer: Contains all Dapper SQL queries.Data Layer: Manages the Npgsql connection factory.Model Layer: Defines the structure of Properties and Logs.
