🛒 Nexus Commerce | High-Performance E-Commerce Web API
 This is a professional RESTful API for an online store, built with ASP.NET Core 8. It’s designed to be fast, secure, and easy to maintain by following the Onion Architecture and industry best practices.

🏗️ How it's Built (Architecture)
Instead of putting everything in one place, I divided the project into 4 layers to keep the code organized:

Core: Contains the main business rules and entities (Products, Orders, etc.).

Repository: Handles everything related to the Database and data storage.

Shared: A helper layer for common tools used across the project.

API: The front face that handles requests and talks to the outside world.

🛠️ Tech Stack & Tools
Framework: .NET 8.0 & EF Core.

Database: MS SQL Server.

Speed: Redis (Used to make the Shopping Cart super fast).

Security: JWT (Tokens) & Identity Framework for user login.

Payments: Stripe API for secure credit card checkout.

Documentation: Swagger UI (To test the API easily).

🌟 Main Features
1. Products & Discovery
Smart Search: Find products by brand or type.

Easy Browsing: Built-in sorting (price/name) and pagination (pages).

2. Shopping Cart (Basket)
Fast performance using Redis memory storage.

Users can add, update, or clear their cart easily.

3. Checkout & Payments 💳
Integrated with Stripe for real-world payment processing.

Automatically calculates totals, taxes, and shipping fees.

4. User Accounts
Secure Login and Sign-up.

Saves user addresses for faster future checkouts.

💎 Why this code is "Clean"?
Generic Repository: To avoid repeating code for database operations.

Unit of Work: To make sure all database changes happen safely at once.

Result Pattern: The API always gives a clear "Success" or "Error" message.

AutoMapper: To move data smoothly between layers without manual copying.
