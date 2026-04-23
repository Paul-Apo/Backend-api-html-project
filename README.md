# Appointment Booking System - API Backend 🚀

![.NET](https://img.shields.io/badge/.NET-8%20%7C%2010-512BD4?style=for-the-badge&logo=dotnet)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC292B?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/EF%20Core-512BD4?style=for-the-badge&logo=.net)
![Swagger](https://img.shields.io/badge/Swagger-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)

Welcome to the backend repository for the **Appointment Booking System**. This is a fully functional RESTful API built with **ASP.NET Core** and **Entity Framework Core**, designed to seamlessly integrate with a plain HTML/CSS/Vanilla JS frontend.

## 📖 Features
- **User Authentication:** Secure signup and login endpoints utilizing `BCrypt.Net-Next` for password hashing.
- **Service Management:** Read-only endpoints providing dynamic service/product selections.
- **Appointment Booking:** Allows registered users to book and track their service appointments.
- **CORS Configured:** Fully open CORS policies applied, allowing local fetch requests from `file://` or any frontend port without preflight errors.
- **Swagger UI Native:** Interactive documentation pre-installed for effortless API testing.

---

## 🛠️ Tech Stack
- **Framework:** ASP.NET Core Web API 
- **ORM:** Entity Framework Core
- **Database:** Microsoft SQL Server
- **Security:** BCrypt.Net-Next
- **API Documentation:** Swashbuckle (Swagger)

---

## 🚀 Getting Started

### Prerequisites
- [.NET SDK (10.0 / 8.0)](https://dotnet.microsoft.com/download)
- [SQL Server (Express or Developer Edition)](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)

### 1. Database Setup
Ensure you have a database created in your local SQL Server instance named `AppointmentDB`. You must run the original teammate's schema script to generate the `Users`, `Services`, and `Appointments` tables.

### 2. Configure Connection String
Open `appsettings.json` and adjust the `Server=` parameter to match your local SQL server instance. 
*(If you use SQLExpress, it typically looks like `Server=YOUR_PC_NAME\\SQLEXPRESS`)*.

```json
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=AppointmentDB;Integrated Security=True;TrustServerCertificate=True"
  }
```

### 3. Build & Run
Open your terminal in the project root directory and run:

```bash
dotnet restore
dotnet watch run
```
The API will launch automatically, and you should be able to access the Swagger UI interface directly in your browser:
**`http://localhost:<PORT>/swagger`**

---

## 🔌 API Endpoints Reference

Here is a quick look at the core JSON endpoints your frontend can consume via standard `fetch()` mechanisms.

### 👤 Authentication (`/api/auth`)

* **`POST /api/auth/signup`**
  Registers a new user.
  ```json
  {
    "fullName": "John Doe",
    "email": "john@example.com",
    "password": "securepassword123"
  }
  ```

* **`POST /api/auth/login`**
  Authenticates a user and returns their `userId`.
  ```json
  {
    "email": "john@example.com",
    "password": "securepassword123"
  }
  ```

### ✂️ Services (`/api/services`)

* **`GET /api/services`**
  Returns an array of all available services from the database. (No body required).

### 📅 Appointments (`/api/appointments`)

* **`POST /api/appointments`**
  Books a new appointment.
  ```json
  {
    "userID": 1,
    "serviceID": 2,
    "bookingDate": "2024-12-01T14:30:00",
    "userNotes": "Please confirm my appointment."
  }
  ```

* **`GET /api/appointments/{userId}`**
  Fetches all scheduled appointments assigned to a specific user ID. (No body required).
