# CompanyProductApi

An ASP.NET Core Web API that manages the relationship between **Companies** and their **Products** using Entity Framework Core and SQL Server.  
Built with clean architecture and service-layer abstraction to ensure modular, testable, and maintainable code.

## 🏢📦 Overview

This API supports managing companies, the products they own, and retrieving linked data efficiently through well-structured services.

## ✅ Features

- CRUD operations for **Companies** and **Products**
- Each product is assigned to a specific company (one-to-many relationship)
- Retrieve all products for a specific company
- Clean separation of responsibilities using services and interfaces
- SQL Server integration using EF Core

## 🧱 Project Structure

- **Controllers/** – Handle HTTP API requests
- **Models/** – Define `Company` and `Product` entities
- **DTOs/** – Shape data for input and output
- **Services/** – Contain business logic
- **Interfaces/** – Define contracts for services
- **Data/** – Contains `AppDbContext` and configuration
- **Profiles/** – AutoMapper configuration

## 🧠 Key Concepts

- One-to-many relationship (Company → Products)
- Service Layer pattern
- DTO mapping with AutoMapper
- Clean architecture principles
- EF Core Code First with Migrations

## 🛠️ Tech Stack

- ASP.NET Core Web API (.NET 6+)
- Entity Framework Core
- SQL Server (SSMS)
- AutoMapper
- Visual Studio 2022

## 🚀 Getting Started

### 1. Clone the Repository
```bash
git clone https://github.com/YourUsername/CompanyProductApi.git
cd CompanyProductApi
