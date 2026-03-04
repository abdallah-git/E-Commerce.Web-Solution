🛒 Nexus Commerce | High-Performance E-Commerce Web API

A professional RESTful E-Commerce API built with ASP.NET Core 8, designed to be fast, secure, scalable, and maintainable using Onion Architecture and industry best practices.

🏗️ Architecture Overview (Onion Architecture)

The project follows a clean layered structure to ensure separation of concerns and maintainability:

🔹 Core

Contains the main business logic and domain entities such as:

Products

Orders

Customers

Delivery Methods

This layer has no dependency on external frameworks.

🔹 Repository (Infrastructure Layer)

Handles:

Database operations

Entity Framework Core configurations

Data persistence logic

🔹 Shared

Contains:

Common utilities

DTOs

Result pattern implementation

Cross-cutting concerns

🔹 API

The presentation layer that:

Exposes RESTful endpoints

Handles HTTP requests & responses

Manages authentication & authorization

🛠️ Tech Stack & Tools

Framework: .NET 8.0

ORM: Entity Framework Core

Database: Microsoft SQL Server

Caching: Redis (for high-performance basket management)

Authentication: JWT & ASP.NET Core Identity

Payments: Stripe API

API Documentation: Swagger UI

🌟 Main Features
🛍️ Product Management & Discovery

Smart search by brand or type

Sorting (Price / Name)

Pagination support

Clean filtering system

🛒 Shopping Cart (Basket)

High-speed cart management using Redis

Add / Update / Remove items

Clear basket functionality

Persistent cart per user

💳 Checkout & Payments

Secure Stripe integration

Automatic total calculation

Shipping & tax handling

Order creation after successful payment

👤 User Accounts

Secure Registration & Login

JWT-based authentication

Saved user addresses

Protected endpoints

💎 Clean Code Principles Used
✔️ Generic Repository Pattern

Reduces code duplication and centralizes database operations.

✔️ Unit of Work Pattern

Ensures transactional consistency when saving changes.

✔️ Result Pattern

Provides standardized API responses (Success / Failure handling).

✔️ AutoMapper

Handles object mapping between Entities and DTOs efficiently.

✔️ Separation of Concerns

Each layer has a single responsibility, improving scalability and maintainability.


