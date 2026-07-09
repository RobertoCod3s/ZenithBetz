# Architecture

## System Architecture

ZenithBetz follows the **Model-View-Controller (MVC)** architectural pattern with a dedicated **Service Layer** to separate presentation logic, business logic, and data access.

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

## Request Flow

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

## Example: Create Bet Flow

When a user places a sports bet, several components work together to complete the request.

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

## Why Business Logic is Stored in Services

Business rules are implemented inside the service layer rather than controllers.

Examples include:

* Balance validation
* Bet validation
* Transaction creation
* Account updates
* Bet settlement
* Financial calculations

This approach provides several benefits:

* Prevents duplication across controllers.
* Keeps controllers focused on HTTP request handling.
* Allows business rules to be tested independently.
* Improves maintainability as the application grows.

---

## Why Controllers are Thin

Controllers are responsible only for coordinating requests.

A typical controller action:

1. Receives user input.
2. Validates the model.
3. Calls a service.
4. Returns a response.

Because controllers avoid implementing business rules directly, they remain easier to read, maintain, and test.

---

## Dependency Flow

Dependencies move in a single direction throughout the application.

```mermaid
flowchart LR

Controller --> Service

Service --> DbContext

DbContext --> SQLServer[(SQL Server)]
```

This layered dependency structure prevents the presentation layer from directly accessing the database and centralises business logic within the service layer.

---

## Dependency Injection

ZenithBetz uses ASP.NET Core's built-in dependency injection container.

Controllers depend on service interfaces rather than concrete implementations.

Typical dependency chain:

```text
Controller
      ↓
IService
      ↓
Service Implementation
      ↓
ApplicationDbContext
```

Using interfaces reduces coupling and allows services to be mocked during unit testing.

---

## Validation Strategy

Validation is performed at multiple layers:

* Client-side validation provides immediate feedback to users.
* Model validation checks submitted data.
* Service-layer validation enforces business rules before changes are committed to the database.

This layered approach helps protect data integrity and ensures that invalid operations cannot bypass business rules.

---

## Benefits of the Architecture

The chosen architecture provides several advantages:

* Clear separation of concerns.
* Reusable business logic.
* Simplified maintenance.
* Improved unit testability.
* Consistent validation across the application.
* Scalable structure suitable for future enhancements.

Overall, the architecture allows presentation, business logic, and data access to evolve independently while maintaining a clean and organised codebase.
