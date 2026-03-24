# Real Estate CRUD API (ASP.NET Core & Dapper)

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