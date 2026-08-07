# HelpDesk Management System

A full-stack **HelpDesk Management System** built using **ASP.NET Core Web API, ASP.NET Core MVC, Entity Framework Core, SQL Server, Repository Pattern, Service Layer, and xUnit/Moq unit testing**.

The application is designed to manage helpdesk tickets through a layered architecture, with the MVC application consuming backend functionality through RESTful APIs.

---

## 🚀 Features

* Create, view, update, and manage helpdesk tickets
* ASP.NET Core Web API for backend operations
* Entity Framework Core for database access
* SQL Server database
* Repository Pattern for data access abstraction
* ASP.NET Core MVC frontend
* Service Layer for consuming Web API from MVC
* RESTful API endpoints
* Entity Framework Core Migrations
* xUnit unit testing
* Moq-based mocking for unit tests
* Layered and maintainable project architecture

---

## 🏗️ Project Architecture

The project follows a layered architecture:

```text
┌──────────────────────────────┐
│       ASP.NET Core MVC       │
│        Presentation Layer    │
└──────────────┬───────────────┘
               │
               │ HTTP / REST API
               ▼
┌──────────────────────────────┐
│      ASP.NET Core Web API    │
│        Controller Layer      │
└──────────────┬───────────────┘
               ▼
┌──────────────────────────────┐
│       Service / Business     │
│          Logic Layer         │
└──────────────┬───────────────┘
               ▼
┌──────────────────────────────┐
│       Repository Layer       │
│      Repository Pattern      │
└──────────────┬───────────────┘
               ▼
┌──────────────────────────────┐
│       Entity Framework Core  │
│            ORM               │
└──────────────┬───────────────┘
               ▼
┌──────────────────────────────┐
│        SQL Server DB         │
└──────────────────────────────┘
```

### Components

**ASP.NET Core MVC**

* Provides the user interface.
* Communicates with the Web API through a dedicated Service Layer.

**ASP.NET Core Web API**

* Handles HTTP requests and responses.
* Provides RESTful endpoints for helpdesk operations.

**Service Layer**

* Handles business logic.
* Provides abstraction between controllers and repositories.
* Used by the MVC application to consume the Web API.

**Repository Layer**

* Implements the Repository Pattern.
* Provides an abstraction for database operations.

**Entity Framework Core**

* Acts as the ORM.
* Handles communication between the application and SQL Server.

**SQL Server**

* Stores helpdesk and ticket-related data.
* Database schema is managed using EF Core Migrations.

**xUnit + Moq**

* Used for unit testing.
* Moq is used to mock dependencies such as repositories and services.

---

## 🛠️ Technologies Used

| Technology            | Purpose                          |
| --------------------- | -------------------------------- |
| ASP.NET Core Web API  | Backend REST API                 |
| ASP.NET Core MVC      | Frontend/UI                      |
| Entity Framework Core | ORM & database access            |
| SQL Server            | Relational database              |
| Repository Pattern    | Data access abstraction          |
| Service Layer         | Business/API communication logic |
| xUnit                 | Unit testing                     |
| Moq                   | Mocking dependencies             |
| C#                    | Primary programming language     |
| Git & GitHub          | Version control                  |

---

## 📂 Project Structure

```text
HelpDeskManagement/
│
├── HelpDeskAPI/
│   ├── Controllers/
│   ├── Models/
│   ├── Data/
│   ├── Repositories/
│   ├── Services/
│   ├── Migrations/
│   └── Program.cs
│
├── HelpDeskMVC/
│   ├── Controllers/
│   ├── Models/
│   ├── Services/
│   ├── Views/
│   └── Program.cs
│
├── HelpDeskTests/
│   ├── Controllers/
│   ├── Services/
│   └── Repositories/
│
├── README.md
└── HelpDeskManagement.sln
```

> The exact folder names may vary depending on the final project structure.

---

## 🗄️ Database Setup

The application uses **Microsoft SQL Server** with **Entity Framework Core**.

### 1. Configure Connection String

Update the connection string in the API project's `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=HelpDeskDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Replace `YOUR_SERVER` with your SQL Server instance.

For example:

```text
Server=localhost;Database=HelpDeskDB;Trusted_Connection=True;TrustServerCertificate=True;
```

---

## 🔄 Entity Framework Core Migrations

Open the terminal in the API project directory.

Create a migration:

```bash
dotnet ef migrations add InitialCreate
```

Apply the migration to SQL Server:

```bash
dotnet ef database update
```

This creates/updates the required database and tables.

---

## ▶️ Running the Application

### Step 1 — Clone the Repository

```bash
git clone https://github.com/vidhisoma/HelpDeskManagement.git
```

Navigate into the project:

```bash
cd HelpDeskManagement
```

### Step 2 — Restore Dependencies

```bash
dotnet restore
```

### Step 3 — Apply Database Migrations

```bash
dotnet ef database update
```

### Step 4 — Run the Web API

Navigate to the API project:

```bash
cd HelpDeskAPI
dotnet run
```

The API will start on the configured localhost port.

### Step 5 — Run the MVC Application

Open another terminal and navigate to the MVC project:

```bash
cd HelpDeskMVC
dotnet run
```

Open the URL displayed in the terminal/browser.

---

## 🧪 Running Unit Tests

The project uses **xUnit** for unit testing and **Moq** for mocking dependencies.

Run all tests from the solution directory:

```bash
dotnet test
```

To run tests with detailed output:

```bash
dotnet test --verbosity normal
```

### Testing Approach

Unit tests are designed to test application components independently by mocking external dependencies using Moq.

For example:

```text
Test
 │
 ├── Service
 │     └── Mock Repository
 │
 ├── Controller
 │     └── Mock Service
 │
 └── Repository
       └── Mock Dependencies
```

This allows business logic and controller behavior to be tested without relying on the actual SQL Server database.

---

## 🔌 API

The Web API exposes RESTful endpoints for managing helpdesk tickets.

Example endpoint structure:

```text
GET     /api/tickets
GET     /api/tickets/{id}
POST    /api/tickets
PUT     /api/tickets/{id}
DELETE  /api/tickets/{id}
```

> Update the endpoint names above if your implementation uses different routes.

---

## 🔐 Configuration

Before running the application, make sure:

* SQL Server is installed and running.
* The connection string is correctly configured.
* Required .NET SDK is installed.
* Entity Framework Core tools are available.

Install EF Core CLI tools if required:

```bash
dotnet tool install --global dotnet-ef
```

---

## 📋 Requirements Checklist

This project fulfills the required submission components:

* [x] ASP.NET Core Web API
* [x] Entity Framework Core
* [x] Repository Pattern
* [x] SQL Server Database
* [x] Entity Framework Core Migrations
* [x] ASP.NET Core MVC
* [x] MVC consuming Web API through Service Layer
* [x] xUnit Test Project
* [x] Moq-based Unit Tests
* [x] Complete Source Code
* [x] Public GitHub Repository

---

## 👩‍💻 Author

**Vidhi Shukla**

B.Tech CSE
VIT Bhopal University

---

## 🔗 Repository

[HelpDesk Management – GitHub Repository](https://github.com/vidhisoma/HelpDeskManagement?utm_source=chatgpt.com)

---

## 📄 Submission

The GitHub repository URL can be submitted in the provided submission sheet as required.

**GitHub Repository:**
https://github.com/vidhisoma/HelpDeskManagement

---

## ⭐ Acknowledgement

This project was developed as a full-stack ASP.NET Core application demonstrating **Web API development, MVC architecture, Entity Framework Core, Repository Pattern, Service Layer architecture, SQL Server integration, and unit testing with xUnit and Moq**.
