# Known Issues and Limitations

## Overview

ZenithBetz has been developed to meet the functional requirements of the project while demonstrating sound software engineering principles. Although the core functionality has been implemented, several limitations and opportunities for future enhancement have been identified.

---

## Current Limitations

### Manual Event Management

Sporting events, markets, and selections are managed manually within the application. The system does not currently integrate with external sports data providers to retrieve live fixtures, odds, or results.

---

### No Live Odds Updates

Odds are stored when a bet is placed and remain unchanged for that bet. The application does not support real-time odds updates or dynamic pricing.

---

### Limited Reporting

The application provides operational functionality for managing users, accounts, transactions, and bets, but it does not include advanced reporting or analytical dashboards.

Potential future reports include:

* Betting performance
* Account summaries
* Revenue analysis
* Customer activity reports

---

### Single Application Deployment

The system is designed as a single ASP.NET Core MVC application. It is not distributed across multiple services or designed for horizontal scaling.

---

### Basic Search and Filtering

Search and filtering functionality is limited to the requirements of the project. More advanced searching, sorting, and filtering capabilities could improve usability for larger datasets.

---

### Limited Notification Features

The application does not currently provide notifications such as:

* Email confirmations
* SMS notifications
* In-application alerts
* Push notifications

---

### Security Enhancements

While the application uses ASP.NET Identity for authentication and authorisation, additional security features could be implemented, including:

* Two-factor authentication (2FA)
* Audit logging
* Account lockout reporting
* Enhanced password policies

---

### File Management

The system does not currently support file uploads or document management for user verification or account administration.

---

## Technical Limitations

### No External API Integration

The application currently operates independently and does not integrate with external services such as:

* Sports data providers
* Payment gateways
* Notification services
* Third-party authentication providers

---

### Limited Performance Optimisation

The project focuses on correctness, maintainability, and clean architecture. Additional performance optimisations that could be considered include:

* Additional database indexes
* Query optimisation
* Response caching
* Asynchronous background processing

---

### Logging and Monitoring

Basic error handling is implemented; however, production-grade monitoring and structured logging solutions have not been fully integrated.

Future improvements could include centralised logging and application monitoring.

---

## Future Enhancements

Possible future improvements include:

* Live sports data integration
* Real-time odds updates
* Automated bet settlement
* Advanced reporting dashboards
* Enhanced search and filtering
* User notifications
* Additional betting markets
* Administrative analytics
* Mobile-responsive enhancements
* Performance optimisation through additional indexing and caching

---

## Conclusion

ZenithBetz successfully demonstrates the principles of an ASP.NET Core MVC application with a layered architecture, service-based business logic, and Entity Framework Core persistence. The identified limitations do not affect the core functionality required by the project but highlight areas that could be expanded in a production environment.
