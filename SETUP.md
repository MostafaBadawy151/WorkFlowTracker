# Workflow Tracker API – Setup Guide

##  Overview
The **Workflow Tracker API** is an ASP.NET Core Web API for managing workflows and tracking process steps with validation and logging. It follows the **Repository + Service** pattern for clean architecture and maintainability.

---

## Setup Steps

###  Prerequisites
Make sure the following are installed:
- **.NET 8 SDK** or later  
- **SQL Server**  
- **Visual Studio 2022** or **VS Code**  
- **Postman** (for API testing)

---

###  Configure Database
- Open `appsettings.json` and update your SQL Server connection string.
- Run The Project and Automatically will execute migrations and update database

###  Register Dependencies
- Repositories, services, and logging are already registered in the dependency injection container.  
- API versioning and Swagger documentation are enabled by default.

### Run the Application

###  Test the API (API Collection Included)
You can test the endpoints directly via Swagger or Postman.  
Main endpoints include:
- `/api/v1/workflows` – manage workflows  
- `/api/v1/processes` – start, execute, and query processes  



---

###  Logging & Error Handling
- Logging is enabled using `ILogger`.  
- All service operations are wrapped in `try-catch` blocks.  
- Errors are handled gracefully and returned as structured responses.