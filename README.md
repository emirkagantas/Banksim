# BankSim – Banking Simulation Project

## Overview
BankSim is a .NET Core–based banking simulation project with a modular architecture.
It supports core banking features such as account management, transactions, currency conversion, and invoice payments.
The solution also includes a separate Invoice.API service for managing and paying utility bills.

---

## Prerequisites
- .NET SDK 8 or later
- SQL Server
- Redis Server (must be running before starting the project)
  Default: localhost:6379
- RabbitMQ Server (required for transfer notifications and tests)
  Default: localhost:5672

---

## Project Structure
```
BankSim.sln
├── BankSim.API            # Main banking API (accounts, transactions, authentication)
├── BankSim.Application    # Business logic and services
├── BankSim.Domain         # Entities, enums, interfaces
├── BankSim.Infrastructure # Data access layer (EF Core, repositories)
├── BankSim.Ui             # MVC-based frontend
├── Invoice.API            # Independent API for invoice management
└── BankSim.Tests          # Unit tests (xUnit + Moq + InMemoryDb)
```

---

## Features
### BankSim.API
- JWT Authentication – Secure login and token-based access
- Account Management – Create, view, and manage accounts
- Transactions – Money transfers between accounts
- Currency Conversion – Automatic FX rate handling for multi-currency transfers
- Email Notifications – Automatic notifications after transfers
- Redis Caching – Faster data access for frequently requested data

### Invoice.API
- Invoice Listing – Retrieve invoices for a customer
- Invoice Payment – Pay bills using linked bank accounts (BankSim API)
- Validation – Prevents duplicate payments, validates TCKN, and checks due dates

---

## Testing
- xUnit + Moq for unit testing
- EF Core InMemory for database tests
- Transaction service tests:
  - Currency conversion usage
  - Insufficient balance
  - Negative/zero amounts
  - Account not found
- Invoice API tests:
  - Missing bearer token
  - Invoice not found
  - TCKN mismatch
  - Already paid invoices

Run tests:
dotnet test

---

## How to Run
1. Clone the repository:
   git clone https://github.com/emirkagantas/Banksim.git
   cd Banksim

2. Start Redis server (must be running at localhost:6379).

3. Set up the database:
   dotnet ef database update --project BankSim.Infrastructure

4. Set your own keys (never commit real values).
   The values in appsettings.json are placeholders. Use user-secrets for the API:
   cd Banksim.API
   dotnet user-secrets init
   dotnet user-secrets set "Jwt:Key" "<at least 32 characters>"
   dotnet user-secrets set "ExchangeRateApi:ApiKey" "<your exchangerate.host key>"
   cd ..

   For the notification service, set these environment variables (PowerShell):
   $env:BANKSIM_SMTP_USER = "<your gmail address>"
   $env:BANKSIM_SMTP_PASSWORD = "<gmail app password>"

5. Run the APIs:
   dotnet run --project BankSim.API
   dotnet run --project Invoice.API

6. Run the UI:
   dotnet run --project BankSim.Ui

7. Open in browser:
   - BankSim API Swagger: https://localhost:7291/swagger
   - Invoice API Swagger: https://localhost:7035/swagger
   - UI: https://localhost:7284

---

Developed by Emir Kagan Tas
