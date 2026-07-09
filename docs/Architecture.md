# Architecture

## System Architecture

ZenithBetz follows the **Model-View-Controller (MVC)** architectural pattern with a dedicated **Service Layer** to separate presentation and business logic

Instead of placing business logic inside controllers, controllers delegate operations to services, which enforce business rules and communicate with the database through Entity Framework Core.

This separation improves maintainability, readability, and testability.

---

## Overall Architecture
```text
ZenithBetz
│
├── Controllers
├── Services
│     ├── Interfaces
│     └── Implementations
├── Models
│     ├── DTOs
│     └── ViewModels
├── Data
│
├── Views
│
├── Tests
│
└── wwwroot
```

```mermaid
flowchart TD

A[Browser] --> B[Controller]
B --> C[Service]
C --> D[Entity Framework Core]
D --> E[(SQL Server)]
E --> D
D --> C
C --> B
B --> F[View]
F --> A
```

---

## Layer Responsibilities

### Views

Views are responsible for displaying information to users and collecting input through forms. Razor Views generate the HTML returned to the browser while keeping presentation separate from application logic.

Responsibilities include:

* Displaying data
* Rendering forms
* Showing validation messages
* Navigating between pages

Views do not contain business logic or database operations.

---

### Controllers

Controllers act as the entry point for incoming HTTP requests.

Their primary responsibilities are:

* Receiving requests
* Validating model state
* Calling the appropriate service
* Returning a view or redirecting the user

Controllers remain intentionally lightweight by delegating business operations to the service layer.

---

### Services

The service layer contains the application's business logic.

Services coordinate operations such as:

* User management
* Account management
* Transaction processing
* Bet placement
* Bet settlement
* Balance calculations
* Validation of business rules

Keeping this logic inside services allows the same rules to be reused across multiple controllers and simplifies unit testing.

---

### Models

Models represent the application's domain entities and the data stored within the database.

Additional DTOs and ViewModels are used to transfer data between layers without exposing unnecessary information.

---

### Entity Framework Core

Entity Framework Core acts as the data access layer.

Responsibilities include:

* Querying data
* Persisting changes
* Managing entity relationships
* Applying migrations
* Tracking entity changes

The rest of the application interacts with the database through the `ApplicationDbContext`.

---

## Entity Diagrams

Entity diagrams illustrate the database structure used by the application. They show the entities (tables), their attributes (columns), primary keys, foreign keys, and the relationships between entities.

Examples in this project include:

- User → Account
- Account → Transaction
- Account → Bet
- Event → Market
- Market → Selection

```mermaid
erDiagram

    USER ||--o{ ACCOUNT : owns

    ACCOUNT_TYPE ||--o{ ACCOUNT : classifies

    CATEGORY ||--o{ ACCOUNT : categorizes

    ACCOUNT ||--o{ BET : places

    ACCOUNT ||--o{ TRANSACTION : records

    EVENT ||--o{ MARKET : has

    MARKET ||--o{ SELECTION : contains

    EVENT ||--o{ BET : bet_placed_on

    SELECTION ||--o{ BET : selected_by

    BET ||--o{ TRANSACTION : generates

    TRANSACTION_TYPE ||--o{ TRANSACTION : defines

    USER {
        int UserId PK
        int IdNumber UNIQUE
        string Title
        string FirstName
        string Surname
        string Email
        datetime DateCreated
    }

    ACCOUNT {
        int AccountId PK
        string AccountName
        decimal Balance
        datetime DateCreated
        datetime DateClosed
        bool IsClosed
        int AccountTypeId FK
        int CategoryId FK
        int UserId FK
    }

    ACCOUNT_TYPE {
        int Id PK
        string Name
    }

    CATEGORY {
        int Id PK
        string Name
    }

    EVENT {
        int EventId PK
        string Name
        string Type
        datetime EventDate
    }

    MARKET {
        int MarketId PK
        int EventId FK
        string Name
    }

    SELECTION {
        int SelectionId PK
        int MarketId FK
        string Name
        decimal Odds
    }

    BET {
        int BetId PK
        decimal Stake
        decimal Odds
        datetime DateCreated
        datetime DateResolved
        string Result
        decimal PayoutAmount
        int AccountId FK
        int EventId FK
        int SelectionId FK
    }

    TRANSACTION {
        int TransactionId PK
        string Number
        datetime TxnDate
        datetime CaptureDate
        decimal Amount
        int AccountId FK
        int BetId FK
        int TxnTypeId FK
    }

    TRANSACTION_TYPE {
        int TxnTypeId PK
        string Name
    }
```

---

## Database Views

Database views are reusable SQL queries that combine and present database data in a simplified format and should not be confused with MVC Views used to render web pages.

| View | Purpose |
|--------|---------|
| vw_Account_Balance | Provides account balance calculated from all transactions placed in account. |
| vw_BetView | Provides a consolidated view of bets, events, markets, and selections for reporting and display purposes. |

## Sequence Diagrams
### Request Flow

The following diagram illustrates how a typical request moves through the system.

```mermaid
sequenceDiagram

actor User

User->>Controller: HTTP Request
Controller->>Service: Execute Business Logic
Service->>DbContext: Query / Update Data
DbContext->>Database: SQL Operations
Database-->>DbContext: Results
DbContext-->>Service: Entities
Service-->>Controller: Result
Controller-->>User: Razor View / Redirect
```

---

### General Code Flow

When a user places a bet, these components work together to complete the request.

```mermaid
flowchart TD

A[User Selects Bet]

A --> B[BetController]

B --> C[BetService]

C --> D{Validate Account}

D -->|Valid| E{Validate Balance}

D -->|Invalid| X[Return Error]

E -->|Sufficient Funds| F[Create Bet]

E -->|Insufficient Funds| X

F --> G[Create Transaction]

G --> H[Update Account Balance]

H --> I[Save Changes]

I --> J[Return Success]
```

---
#### Example: Create Bet Flow
```mermaid
sequenceDiagram

actor User

participant View
participant BetController
participant BetService
participant DbContext
participant SQL

User->>View: Select Event
User->>View: Select Market
User->>View: Select Selection
User->>View: Enter Stake
User->>View: Place Bet

View->>BetController: POST CreateBet(dto)

BetController->>BetService: CreateSportBetAsync(dto)

BetService->>DbContext: Retrieve Account
DbContext->>SQL: Query Account
SQL-->>DbContext: Account
DbContext-->>BetService: Account

BetService->>BetService: Validate Balance

BetService->>DbContext: Retrieve Selection + Market
DbContext->>SQL: Query Selection
SQL-->>DbContext: Selection
DbContext-->>BetService: Selection

BetService->>BetService: Derive MarketId
BetService->>BetService: Derive EventId

BetService->>DbContext: Create Bet

BetService->>DbContext: Create Debit Transaction

BetService->>DbContext: Update Account Balance

DbContext->>SQL: Save Changes
SQL-->>DbContext: Success

DbContext-->>BetService: Success
BetService-->>BetController: Bet Created

BetController-->>View: Success Message
View-->>User: Bet Successfully Created
```

## Admin User Journey

```mermaid
   flowchart TD

    A[Admin Opens App]

    B[Users List Page]

    A --> B

    B --> C[Search Users]
    B --> D[Create New User]
    B --> E[Select User]

    E --> F[User Details Page]

    F --> G[Edit User]

    F --> H[Delete User Attempt]

    H --> I{User Has Accounts?}

    I -->|Yes| J[Error Cannot Delete]

    I -->|No| K[User Deleted]

    F --> L[Create Account]

    F --> M[Select Account]

    M --> N[Account Details Page]

    N --> O[Edit Account]

    O --> P[Save Changes]

    N --> Q[Add Transaction]

    Q --> R[Enter Transaction Details]

    R --> S[Save Transaction]

    N --> T[Edit Transaction]

    T --> U[Update Transaction]

    N --> V[Close Account Attempt]

    V --> W{Balance = 0?}

    W -->|Yes| X[Close Account]

    W -->|No| Y[Error Cannot Close]

    N --> Z[View Bets]

    Z --> AA[Resolve Bet]

    AA -->|Win| AB[Payout Transaction Created]

    AA -->|Loss| AC[No Payout]

```