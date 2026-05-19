# Purchase Transaction Management System

A full-stack application for recording and managing purchase transactions in USD, with integrated currency conversion using the US Treasury Reporting Rates of Exchange.

## 🎯 Scope & Impact

### Scope
The project focuses on building a reliable and user-friendly system for:
- Recording purchase transactions with strict data validation.
- Automating currency conversion based on historical US Treasury data.
- Ensuring system reliability through idempotency and resilience patterns.
- Providing a containerized environment for consistent deployment across different platforms.

### Impact
- **Accuracy:** Eliminates manual calculation errors by using official government exchange rates.
- **Reliability:** The implementation of idempotency keys prevents duplicate billing or data entry errors during network instabilities.
- **Performance:** Strategic use of in-memory caching reduces latency and avoids hitting external API rate limits.
- **Maintainability:** A clean, decoupled architecture allows for easy extension (e.g., adding more currencies or different data providers).

## 💡 Proposed Solution

The system is designed as a distributed application consisting of a **React SPA** and a **.NET Web API**. 

1.  **Backend Integrity:** Leverages EF Core for data persistence and FluentValidation to enforce business rules at the API boundary.
2.  **External Integration:** A dedicated service layer manages communication with the US Treasury API, featuring a 6-month "lookback" logic to ensure a valid rate is always found according to regulatory requirements.
3.  **Resilience Layer:** Uses Polly to implement "Standard Resilience" (retry, timeout, circuit breaker) for all external HTTP calls, ensuring the system remains stable even if the Treasury API is intermittent.
4.  **Frontend Experience:** A responsive TypeScript/React interface that provides real-time feedback and clear error messaging.

## 📅 Implementation Plan

1.  **Phase 1: Foundation & Data Modeling**
    - Setup SQLite database and EF Core migrations.
    - Define core `Transaction` entity and DTOs.
2.  **Phase 2: API Development & Business Logic**
    - Implement `TransactionsController` for CRUD operations.
    - Develop `TreasuryRatesService` with historical lookback logic.
    - Add `IdempotencyFilter` to handle POST request safety.
3.  **Phase 3: Frontend Integration**
    - Create React components for transaction entry and list views.
    - Implement Axios-based API client with error handling.
    - Add currency conversion interaction within the UI.
4.  **Phase 4: Optimization & Resilience**
    - Integrate `IMemoryCache` for rate caching.
    - Configure Polly resilience policies.
    - Setup Global Exception Handling for consistent API responses.
5.  **Phase 5: Containerization & DevOps**
    - Author Dockerfiles for both services.
    - Orchestrate the stack using Docker Compose.

## 🛠️ Tech Stack

### Backend
- **Framework:** ASP.NET Core 10 (Web API)
- **Database:** SQLite with Entity Framework Core
- **Validation:** FluentValidation
- **Resilience:** Polly (Standard Resilience Handler)
- **Caching:** In-memory caching for API results
- **API Documentation:** Swagger / OpenAPI

### Frontend
- **Framework:** React 18 with TypeScript
- **Build Tool:** Vite
- **Styling:** CSS Modules
- **HTTP Client:** Axios
- **Testing:** Vitest & React Testing Library

### Infrastructure
- **Containerization:** Docker & Docker Compose

## 🏗️ Architectural Flows

### 📊 Workflow Visualizations

#### 1. Transaction Recording Flow
```mermaid
sequenceDiagram
    participant User
    participant Frontend
    participant API as Backend API
    participant DB as SQLite DB

    User->>Frontend: Enter Transaction Details
    Frontend->>API: POST /api/transactions (with Idempotency-Key)
    API->>API: Validate Request (FluentValidation)
    API->>API: Check Idempotency Cache
    API->>DB: Save Transaction
    DB-->>API: Success
    API-->>Frontend: 201 Created
    Frontend-->>User: Show Success Message
```

#### 2. Currency Conversion Flow
```mermaid
sequenceDiagram
    participant User
    participant Frontend
    participant API as Backend API
    participant DB as SQLite DB
    participant Cache as Memory Cache
    participant Treasury as US Treasury API

    User->>Frontend: Click Convert (Select Currency)
    Frontend->>API: GET /api/transactions/{id}/convert?currency=XYZ
    API->>DB: Fetch Original Transaction
    DB-->>API: Transaction Details
    API->>Cache: Check for cached rate
    alt Rate in Cache
        Cache-->>API: Exchange Rate
    else Rate not in Cache
        API->>Treasury: Fetch Rate (6-month lookback)
        Treasury-->>API: Rate Data
        API->>Cache: Store Rate
    end
    API->>API: Calculate Converted Amount
    API-->>Frontend: Converted Data (Original + Rate + Result)
    Frontend-->>User: Display Conversion Results
```

### 1. Transaction Life Cycle
- **Creation:** Transactions are submitted via the frontend. The backend utilizes a custom **Idempotency Filter** (`Idempotency-Key` header) to prevent duplicate processing of the same request.
- **Validation:** Requests are validated using **FluentValidation**, ensuring descriptions are under 50 characters, dates are not in the future, and amounts are positive and rounded to 2 decimal places.
- **Persistence:** Data is stored in a SQLite database via EF Core.

### 2. Currency Conversion Logic
When a user requests a conversion:
1. The backend retrieves the original transaction from the database.
2. The `TreasuryRatesService` is called to find an exchange rate for the target currency.
3. **External Integration:** The service queries the [US Treasury Reporting Rates of Exchange API](https://fiscaldata.treasury.gov/datasets/treasury-reporting-rates-exchange/treasury-reporting-rates-of-exchange).
4. **Logic:** It searches for a rate that is valid within 6 months *prior* to the transaction date. If multiple rates exist, the one closest to the transaction date is used.
5. **Caching:** Results from the external API are cached for 24 hours to improve performance and reduce external load.
6. **Resilience:** External calls are wrapped in a **Standard Resilience Handler** (Retry, Circuit Breaker, etc.) to handle transient failures gracefully.

### 3. Error Handling
A **Global Exception Handler** middleware captures all unexpected errors and returns standard [RFC 7807 Problem Details](https://tools.ietf.org/html/rfc7807) responses, ensuring a consistent API contract even during failures.

## 🚦 Getting Started

### Using Docker (Recommended)
The easiest way to run the entire stack is using Docker Compose.

```bash
docker-compose up --build
```
- **Frontend:** http://localhost:8080
- **Backend API:** http://localhost:5000
- **Swagger UI:** http://localhost:5000/swagger

### Manual Setup

#### Backend
1. Navigate to `Backend/PurchaseTransactions.Api`.
2. Ensure you have the .NET 10 SDK installed.
3. Run migrations: `dotnet ef database update` (if tools are installed) or simply run the app, as it migrates on startup.
4. Run the application:
   ```bash
   dotnet run
   ```

#### Frontend
1. Navigate to `Frontend`.
2. Install dependencies:
   ```bash
   npm install
   ```
3. Start the development server:
   ```bash
   npm run dev
   ```

## 🧪 Testing & Verification

The project follows a multi-layered testing strategy to ensure both business logic and system integration are verified.

### Backend Verification
- **Unit Tests:** Located in `Backend/PurchaseTransactions.Tests`, focusing on core business rules:
    - `TreasuryRatesServiceTests.cs`: Verifies the 6-month lookback logic and caching behavior.
    - `CreateTransactionRequestValidator.cs`: Ensures data integrity constraints.
- **Integration Tests:** 
    - `TransactionsControllerTests.cs`: Tests end-to-end API flows including database persistence and error handling.
- **Manual Verification:** Use the Swagger UI at `http://localhost:5000/swagger` to interact with the API endpoints directly.

### Frontend Verification
- **Component Testing:** Located in `Frontend/src/test`, utilizing Vitest and React Testing Library:
    - `TransactionForm.test.tsx`: Validates form submission, validation error displays, and successful API integration.
- **Service Layer Testing:** Mocks Axios responses to verify the `api.ts` service logic.

### End-to-End Verification
- **Docker Validation:** Running `docker-compose up` verifies the networking and integration between the React frontend, .NET backend, and the SQLite database in a production-like environment.

## 📖 API Documentation

### Key Endpoints
- `POST /api/transactions`: Create a new transaction.
- `GET /api/transactions`: Retrieve all transactions.
- `GET /api/transactions/{id}`: Retrieve a specific transaction.
- `GET /api/transactions/{id}/convert?currency={currency}`: Retrieve a transaction with its amount converted to the specified currency.

## 🧠 Architectural Decisions (ADR)

- **SQLite Database:** Chosen for local portability, ease of evaluation, and to minimize external dependencies for this prototype. In a production environment with high concurrency, this would be swapped for PostgreSQL or SQL Server.
- **In-Memory Caching:** Used to cache exchange rates and idempotency keys to prevent hitting external API limits and ensure fast responses. Chosen over a distributed cache (like Redis) to keep the initial deployment architecture simple.
- **CSS Modules:** Selected for the React frontend over utility-first frameworks (like Tailwind) to maintain strict styling encapsulation and keep the component files uncluttered.
- **Polly Resilience:** The US Treasury API can sometimes have transient delays. Implementing a standard resilience handler (retries with exponential backoff) ensures the application remains robust against these minor network hiccups.

## 🚀 Future Improvements

While the current implementation fulfills the core requirements, a production-grade scale-up would benefit from:
- **Distributed Caching:** Migrating from `IMemoryCache` to **Redis** to allow the API to run across multiple scaled instances without losing cache coherence.
- **Database Migration:** Moving from SQLite to a robust RDBMS like **PostgreSQL** to handle concurrent write locks better.
- **Authentication/Authorization:** Implementing OAuth2 / JWT to secure the endpoints and track transactions per user.
- **Frontend State Management:** Introducing React Query or Redux if the transaction list grows large enough to require complex client-side caching and pagination.

## 📋 Assumptions & Considerations
- **Date Accuracy:** The system assumes the "transaction date" provided by the user is the date the purchase occurred.
- **Currency Availability:** If no exchange rate is found within the 6-month window required by the Treasury API, the system returns a `404 Not Found` with a specific error message.
- **Precision:** All currency calculations are rounded to 2 decimal places as per standard financial practices.
