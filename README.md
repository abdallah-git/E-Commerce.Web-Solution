🛒 Nexus Commerce | High-Performance E-Commerce Web API
A scalable, production-ready RESTful API built with ASP.NET Core 8.0

This project is a sophisticated e-commerce backend solution engineered to handle complex business logic, secure payments, and high-concurrency data management. Developed with a focus on Clean Code principles and Domain-Driven Design (DDD) concepts.

🏛️ Architectural Blueprint: Onion Layered Pattern
The system is built using Onion Architecture to ensure the core business logic remains decoupled from external frameworks and UI concerns, maximizing testability and maintainability.

Core (Domain & Application): The engine room. Contains POCO entities, business-specific logic, and service abstractions (Interfaces).

Infrastructure (Persistence): Powered by EF Core, this layer handles data access, migrations, and the implementation of repository patterns.

Shared Kernel: A cross-cutting library providing global utilities, custom exception types, and standardized response models.

Presentation (Web API): The entry point. Manages HTTP protocols, DTO mapping, and middleware orchestration.

💎 Engineering Patterns & Best Practices
Result Pattern: Standardized operation responses to eliminate exception-driven flow, improving API predictability.

Specification Pattern: A powerful approach to encapsulate query logic (filtering, sorting, and paging) into reusable objects.

Unit of Work & Generic Repository: Centralized data transactions to ensure "all-or-nothing" database integrity.

Global Error Handling: Middleware-based exception management for consistent, secure API responses.

🛠️ The Tech Stack
Runtime: .NET 8.0 (C#)

Data Store: MS SQL Server (Relational) & Redis (In-memory for fast Basket management)

Security: ASP.NET Core Identity & JWT (JSON Web Tokens)

Mapping: AutoMapper for seamless Object-to-Object transformation.

Payment Gateway: Stripe API Integration.

Documentation: Swagger / OpenAPI.

🚀 Key Modules & Capabilities
🔑 1. Identity & Access Management
Secure authentication using JWT with role-based authorization.

Profile management including user-specific shipping address persistence.

📦 2. Intelligent Product Catalog
Advanced Querying: Dynamic filtering by Brand/Type.

Smart Sorting: Order by price, name, or relevance.

Pagination: Optimized data fetching for smooth frontend performance.

⚡ 3. High-Speed Basket (Redis Powered)
Leverages Redis for sub-millisecond cart operations.

Persistent basket states across sessions for a seamless user journey.

💳 4. Financial & Checkout Pipeline
Stripe Integration: Secure Payment Intent creation and automated status synchronization.

Automated Logistics: Dynamic calculation of subtotals, shipping costs, and tax.

Order History: Comprehensive tracking of past orders and real-time status updates.
