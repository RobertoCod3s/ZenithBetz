# Testing Documentation

## Overview

Testing was performed to verify that the application's core business logic behaves correctly under both valid and invalid conditions. The primary focus of testing was the service layer, where business rules such as account validation, transaction processing, and bet placement are implemented.

The tests ensure that business logic can be verified independently of the user interface, improving confidence in the correctness and maintainability of the application.

---

## Testing Environment

| Component               | Technology         |
| ----------------------- | ------------------ |
| Testing Framework       | xUnit              |
| Mocking Framework       | Moq                |
| Assertions              | FluentAssertions   |
| Language                | C#                 |
| Development Environment | Visual Studio 2022 |

---

## Test Strategy

The application primarily uses **unit testing** to verify business logic.

Dependencies such as repositories and services are mocked where appropriate to isolate the component under test.

The testing approach focuses on:

* Validating business rules
* Verifying expected outputs
* Preventing regression
* Handling invalid input
* Ensuring financial calculations remain accurate

---

## Running the Tests

### Using Visual Studio

1. Open the solution.
2. Build the project.
3. Open **Test Explorer**.
4. Select **Run All Tests**.

### Using the .NET CLI

```bash
dotnet test
```

---

## Test Data

The tests use controlled test data to simulate application behaviour.

Typical test data includes:

* Valid and invalid users
* Multiple betting accounts
* Deposit and withdrawal transactions
* Sport betting scenarios
* Lotto betting scenarios
* Bets with sufficient and insufficient balances

Using predictable test data ensures that test results remain repeatable.

---

## Test Categories

### User Tests

The following functionality is verified:

* Creating a user
* Preventing duplicate users
* Retrieving user information
* Updating user details
* Validation of required fields

---

### Account Tests

Testing verifies that:

* Accounts are created successfully.
* Unique account numbers are generated.
* Accounts are linked to the correct user.
* Invalid account creation is prevented.
* Account balances are correctly maintained.

---

### Transaction Tests

Transaction tests verify:

* Deposits increase account balances.
* Withdrawals decrease account balances.
* Invalid transaction amounts are rejected.
* Debit and credit transactions behave correctly.
* Transaction records are successfully stored.

---

### Sport Bet Tests

Sport betting tests verify:

* Bets are successfully created.
* Accounts have sufficient balance.
* Invalid selections are rejected.
* Stake values are validated.
* Debit transactions are generated when a bet is placed.
* Account balances are updated after betting.

---

### Lotto Bet Tests

Lotto testing verifies:

* Lotto selections are accepted.
* Bets are created successfully.
* Stake validation is enforced.
* Financial transactions are generated correctly.

---

## Manual Testing

In addition to automated unit tests, the application was manually tested through the user interface.

The following workflows were verified:

* Creating users
* Managing accounts
* Recording transactions
* Placing sport bets
* Placing lotto bets
* Resolving bets
* Navigation between pages
* Validation messages
* Error handling

---

## Example Manual Test Cases

| Test Case            | Expected Result                 | Status |
| -------------------- | ------------------------------- | ------ |
| Create User          | User created successfully       | Passed |
| Create Account       | Account linked to user          | Passed |
| Deposit Funds        | Account balance increases       | Passed |
| Withdraw Funds       | Account balance decreases       | Passed |
| Place Sport Bet      | Bet created and balance updated | Passed |
| Place Lotto Bet      | Bet stored successfully         | Passed |
| Resolve Winning Bet  | Payout transaction created      | Passed |
| Resolve Losing Bet   | No payout generated             | Passed |
| Invalid Stake        | Validation message displayed    | Passed |
| Insufficient Balance | Bet rejected                    | Passed |

---

## Test Results

The implemented tests demonstrate that the application's business logic behaves as expected under normal operating conditions.

Testing confirms:

* Business rules are enforced.
* Financial calculations remain consistent.
* Invalid operations are prevented.
* Service-layer methods return the expected results.
* Changes to business logic can be verified without relying on the user interface.

---

## Screenshots

Screenshots of successful test execution may be included to demonstrate the passing test suite.

Suggested screenshots include:

* Visual Studio Test Explorer
* Successful test execution summary
* Example passing unit tests

---

## Limitations

The current testing implementation focuses primarily on unit testing.

The following areas could be expanded in future versions:

* Integration testing
* End-to-end UI testing
* Performance testing
* Load testing
* Security testing

---

## Summary

The testing strategy focuses on validating the application's business logic through unit tests while supplementing these tests with manual verification of key user workflows. This approach provides confidence that the system satisfies the functional requirements while remaining maintainable and suitable for future development.
