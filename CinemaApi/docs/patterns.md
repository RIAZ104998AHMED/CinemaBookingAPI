
# Cinema Ticket Booking API — Design Patterns Documentation

## Project Overview

The Cinema Ticket Booking API is an ASP.NET Core Web API developed using C# (.NET 10), Entity Framework Core and PostgreSQL. The application manages cinema screenings, ticket prices, seat reservations, payments and booking statuses.

The project uses object-oriented design patterns to separate responsibilities, reduce coupling and make the application easier to extend and maintain.

Each section of this document describes a design pattern, its purpose, participating classes, implementation decisions and testing results.

---

## T1 — Ticket Pricing: Strategy Pattern

### 1. Problem Description

The cinema offers four ticket categories: Adult, Student, Child and Senior. Each category follows a different pricing rule.

The pricing rules are:

| Ticket Category | Pricing Rule |
|---|---|
| Adult | 100% of the session base price |
| Student | 70% of the base price for sessions starting before 17:00; otherwise 100% |
| Child | 50% of the session base price |
| Senior | 60% of the session base price |

The system must calculate prices based on the selected cinema session and return the results through an HTTP API.

Implementing all calculations inside one controller using multiple category-based conditional statements would make the pricing logic harder to maintain and extend.

### 2. Selected Design Pattern

**Pattern:** Strategy

**Category:** Behavioral Design Pattern

The Strategy pattern defines a family of algorithms, encapsulates each algorithm in a separate class and allows them to be used interchangeably through a common interface.

I selected this pattern because ticket categories use different pricing algorithms but share the same purpose: calculating a price for a cinema session.

### 3. Implementation Structure

The implementation consists of the following classes:

| Class / Interface | Responsibility |
|---|---|
| `ITicketPricingStrategy` | Defines the contract for ticket pricing algorithms |
| `AdultPricingStrategy` | Calculates the full ticket price |
| `StudentPricingStrategy` | Applies the student discount based on session start time |
| `ChildPricingStrategy` | Calculates 50% of the base price |
| `SeniorPricingStrategy` | Calculates 60% of the base price |
| `TicketPricingService` | Retrieves sessions and coordinates the pricing strategies |
| `TicketPriceResponse` | Defines the price data returned by the API |
| `SessionsController` | Handles HTTP requests and returns the calculated prices |

All four concrete pricing classes implement `ITicketPricingStrategy`.

The interface defines two members:

- `Category`: identifies the ticket category.
- `CalculatePrice(Session session)`: calculates the category-specific price.

### 4. How the Pattern Works

When a client requests ticket prices for a particular screening, the request is received by `SessionsController`.

The controller delegates the operation to `TicketPricingService`, which retrieves the session information from PostgreSQL using `CinemaDbContext`.

The service receives the available pricing strategies through dependency injection and stores references to them in a dictionary indexed by category name.

Each strategy calculates its price independently using the session's base price and, where necessary, its starting time.

The calculated prices are converted into `TicketPriceResponse` objects and returned to the client.

The controller does not contain category-specific pricing formulas.

### 5. Design Decisions

**Separate pricing algorithms**

Each ticket category is implemented as an independent class. This keeps individual pricing rules isolated and avoids one large conditional structure for all categories.

**Common interface**

The `ITicketPricingStrategy` interface allows the pricing service to use all strategies in a consistent way.

**Dependency injection**

All four pricing strategies are registered with ASP.NET Core dependency injection. The service receives them as `IEnumerable<ITicketPricingStrategy>` instead of creating concrete strategy objects directly.

**Dictionary-based lookup**

The pricing service uses a dictionary to locate a strategy by its category name without a category-based `switch` statement.

**Decimal calculations and rounding**

Discounted prices are calculated using decimal arithmetic and rounded to whole rubles using `MidpointRounding.AwayFromZero`.

**Student discount restriction**

The student discount applies only when the session begins before 17:00. At 17:00 or later, the student pays the full base price.

### 6. UML Class Diagram

The UML diagram is stored in:

`docs/diagrams/T1 diagram.png`

The diagram illustrates the realization relationships between the four concrete strategies and `ITicketPricingStrategy`, together with the associations and dependencies involving the pricing service, controller, database context and response DTO.

The pricing strategies are independently managed through dependency injection. Therefore, an ordinary association is more appropriate than composition between `TicketPricingService` and the strategy implementations.

### 7. API Endpoint

**Method:** GET

**Endpoint:** `/api/sessions/{id}/prices`

The endpoint retrieves the selected cinema session and returns the calculated prices for all four ticket categories.

Example request:

`GET /api/sessions/1/prices`

Expected response:

```json
[
  { "category": "Adult", "price": 400 },
  { "category": "Student", "price": 280 },
  { "category": "Child", "price": 200 },
  { "category": "Senior", "price": 240 }
]
```

If the requested session does not exist, the controller returns HTTP 404.

### 8. Functional Testing

The endpoint was tested using Swagger UI with the seeded PostgreSQL data.

| Test Case | Adult | Student | Child | Senior | HTTP Status |
|---|---:|---:|---:|---:|---|
| Session 1 — 14:00, base 400 | 400 | 280 | 200 | 240 | 200 |
| Session 2 — 19:00, base 400 | 400 | 400 | 200 | 240 | 200 |
| Session 3 — 12:00, base 300 | 300 | 210 | 150 | 180 | 200 |
| Session 99 — does not exist | — | — | — | — | 404 |

All four test cases were reported as successful during functional testing.

Repeatable requests are maintained in the root-level `requests.http` file.

### 9. Advantages and Limitations

The main advantage of the Strategy pattern is the separation of pricing algorithms. Each pricing rule can be modified or tested independently without changing the others.

The implementation also supports the Open/Closed Principle. A new ticket category can be introduced by implementing `ITicketPricingStrategy` and registering the new class in dependency injection.

A limitation is that each ticket category requires a separate implementation class and registration. For a very small application, this introduces more classes than a single conditional calculation. However, the separation is useful because the project is designed to demonstrate extensible pricing behavior.

### 10. Conclusion

The Strategy pattern provides a flexible and maintainable approach to calculating cinema ticket prices.

By separating pricing algorithms from the controller and coordinating them through `TicketPricingService`, the implementation supports interchangeable ticket categories, easier testing and future extension.

The implementation was verified using the required cinema sessions and their expected ticket prices.



## T2 — Schedule Import: Template Method and Factory Method

**Pattern categories:** Template Method (Behavioral), Factory Method (Creational).

**Purpose:** Import cinema screening schedules from JSON and semicolon-separated CSV files while reusing common validation and database persistence logic.

### Implementation

`ScheduleImporterBase` defines `ImportAsync()`, which controls the processing sequence. The concrete classes `JsonScheduleImporter` and `CsvScheduleImporter` inherit this workflow.

The abstract method `CreateParser()` acts as the Factory Method. Each concrete importer overrides it to create its corresponding parser, which implements `IScheduleParser`.

The parser converts uploaded data into `ScheduleImportRow` objects. The shared import workflow validates movie titles, hall names, dates, and prices, then saves accepted sessions using Entity Framework Core.

The API returns a `ScheduleImportResult` containing the number of imported records, skipped records, and validation errors.

**API endpoint:** `POST /api/schedule/import?format=json|csv`

**Benefits:** Reduced duplication, separation of responsibilities, interchangeable file parsers, and easier extension to additional formats.

**UML diagram:** `diagrams/T2 diagram.png`



 