# Task Management API  
A simple Task Management REST API built using **ASP.NET Core 8 Web API** with **Entity Framework Core (EF Core) InMemory Database**.  
This API allows you to create users, manage tasks, update status, assign users, and retrieve data.

---

## ✅ Features
- Create, read, update, and delete tasks  
- Create and list users  
- Assign tasks to users  
- Update task status  
- EF Core InMemory database (no external DB required)  
- Swagger UI documentation  
- Unit tests using xUnit + EFCore.InMemory  

---

## 🚀 Prerequisites
Before running the project, install:

- **.NET 8 SDK**
- **Visual Studio 2022 (v17.8 or later)** or VS Code


To verify .NET:

```sh
dotnet --version



---

###  Run from Terminal

```sh
dotnet restore
dotnet build
dotnet run --project TaskApi_1511
http://localhost:5263
Swagger URL (open manually):
http://localhost:5263/swagger/index.html

## To run all tests:
dotnet test