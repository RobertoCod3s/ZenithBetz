# ZenithBetz

## Project Overview

ZenithBetz is an ASP.NET Core MVC betting management system developed using the Model-View-Controller (MVC) architectural pattern. The application allows users to manage users, betting accounts, financial transactions, and bets while enforcing business rules through a dedicated service layer.

---

## Technology Stack

| Technology            | Purpose                            |
| --------------------- | ---------------------------------- |
| ASP.NET Core MVC      | Web application framework          |
| C#                    | Application programming language   |
| Entity Framework Core | Object Relational Mapping (ORM)    |
| SQL Server            | Relational database                |
| ASP.NET Identity      | Authentication and user management |
| Bootstrap 5           | Responsive user interface          |
| xUnit                 | Unit testing framework             |
| Moq                   | Mocking framework for unit tests   |
| FluentAssertions      | Readable test assertions           |

---

## Project Features

The application provides functionality for managing both betting operations and financial records.

### User Management

* Create and manage users
* Search and filter users
* Role-based access
* User profile management

### Account Management

* Multiple accounts per user
* Automatic account number generation
* Account balance tracking
* Account status management

### Transaction Management

* Deposit and withdrawal processing
* Automatic balance updates
* Transaction history
* Debit and credit support

### Betting System

* Sports betting
* Lotto betting
* Bet settlement
* Automatic stake deduction and payout processing


---

## Navigation Structure

The application consists of the following primary sections:

* Home
* Users
* About
* Contact

---

## Project Structure

```text
ZenithBetz
│
├── Controllers
├── Services
│   ├── Interfaces
│   └── Implementations
├── Models
│   ├── DTOs
│   └── ViewModels
├── Data
├── Views
├── wwwroot
├── Tests
└── Migrations
```

---


## Running the Application

1. Clone the repository.
2. Open the solution in Visual Studio.
3. Restore NuGet packages.
4. Configure the SQL Server connection string.
5. Apply the Entity Framework Core migrations.
6. Run the application.
7. Navigate to the home page using the generated local URL.

---

## Running Unit Tests

Using Visual Studio Test Explorer:

* Build the solution.
* Open Test Explorer.
* Run all tests.

Alternatively:

Using the .NET CLI:

```bash
dotnet test
```

---

## Key Business Features

### Financial Integrity

Account balances are maintained through transaction processing rather than manual editing. Deposits, withdrawals, stakes, and payouts are recorded as financial transactions to provide an auditable history.

### Service Layer Validation

Business rules are implemented within the service layer, ensuring that validation remains consistent regardless of where the operation is initiated.

### MVC Separation

Controllers handle HTTP requests and responses, services implement business logic, Entity Framework Core manages persistence, and Razor Views provide the presentation layer.

### Betting Workflow

Placing a bet validates the selected account, verifies available funds, records the bet, creates the corresponding financial transaction, and updates the account balance.

---

## Documentation

Additional documentation is available in the `docs` folder:

* Architecture.md (Read on Github to view diagrams)
* TestingDocumentation.md
* KnownIssuesAndLimitations.md

---

## Future Improvements

Potential enhancements include:

* Live sports data integration
* Enhanced reporting dashboards
* Improved administrative analytics
* AI Chatbot to interact with system
* Reinforcement learning to chnage layout of main dashboard to most used features
* Additional betting markets
