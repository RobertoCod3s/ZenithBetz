# Testing Documentation

## Overview

The Zenith Betting System was tested using a combination of **unit testing** and **manual end-to-end (E2E) testing** to verify both business logic and complete user workflows.

The service layer was the primary focus of unit testing because it contains the application's business rules, while E2E testing confirmed that the MVC layers work together correctly.

---

## Testing Environment

| Component    | Technology            |
| ------------ | --------------------- |
| Application  | ASP.NET Core MVC      |
| Database     | SQL Server            |
| ORM          | Entity Framework Core |
| Unit Testing | xUnit                 |
| Mocking      | Moq                   |
| Assertions   | FluentAssertions      |

---

## Unit Testing

Unit tests were implemented in the dedicated test project:

```text
Zenith.Tests
```

Mocks were used to isolate dependencies so that each service could be tested independently.

### Services Tested

* UserService
* AccountService
* TransactionService
* BetService

### Key Test Cases

| Service            | Example Test Cases                                                                           |
| ------------------ | -------------------------------------------------------------------------------------------- |
| UserService        | Valid user creation, duplicate ID number, duplicate email, role assignment                   |
| AccountService     | Account creation, account updates, account closure validation, account deletion              |
| TransactionService | Deposits, withdrawals, zero amount validation, future date validation, balance recalculation |
| BetService         | Bet creation, insufficient funds, account validation                                         |

---

## Manual End-to-End (E2E) Testing

Manual testing was performed through the running application to verify complete user workflows.

```text
View
   ↓
Controller
   ↓
Service
   ↓
Database
```

### Key Test Cases

| Test Case                  | Expected Result                                | Status |
| -------------------------- | ---------------------------------------------- | ------ |
| Create User                | User created successfully                      | Pass   |
| Create Account             | Account linked to selected user                | Pass   |
| Create Deposit Transaction | Account balance increases                      | Pass   |
| Create Sport Bet           | Bet created and balance decreases              | Pass   |
| Resolve Winning Bet        | Payout transaction created and balance updated | Pass   |
| Duplicate User             | User creation prevented                        | Pass   |
| Insufficient Funds         | Transaction or bet rejected                    | Pass   |

---

## Test Evidence

Include screenshots demonstrating:

* Successful user creation
* Account creation
* Deposit transaction
* Sport bet placement
* Bet resolution
* Validation messages
* Unit test execution results

---

## Running the Tests

### Unit Tests

```bash
dotnet test
```

### Run the Application

```bash
dotnet run
```

### Manual E2E Test

1. Create a user.
2. Create an account.
3. Create a deposit transaction.
4. Place a sport bet.
5. Verify the account balance decreases.
6. Resolve the bet.
7. Verify the payout transaction and updated balance.

---

## Known Limitations

* UI tests were performed manually.
* Automated browser testing was not implemented.
* Load and performance testing were not performed.
* Testing focused on functional requirements and business rule validation.

---

## Conclusion

Testing confirmed that the application's core business logic and user workflows function as expected. Automated unit tests verify the service layer, while manual end-to-end testing demonstrates that the integrated MVC application operates correctly.
