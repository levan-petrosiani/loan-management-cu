# 🏦 Loan Management System

REST API სასესხო სისტემისთვის, დაწერილი ASP.NET Core 10-ზე, Clean Architecture პრინციპით.

---

## 🏗️ არქიტექტურა

```
LoanManagement/
├── src/
│   ├── LoanManagement.Domain/          # Entities, Enums, Interfaces
│   ├── LoanManagement.Application/     # Services, DTOs, Validators, Exceptions
│   ├── LoanManagement.Infrastructure/  # EF Core, Repositories, SQLite
│   └── LoanManagement.API/             # Controllers, Middleware, Program.cs
└── tests/
    └── LoanManagement.Tests/           # xUnit unit tests
```

---

## ⚙️ ტექნოლოგიები

| ტექნოლოგია | გამოყენება |
|---|---|
| ASP.NET Core 10 | Web API |
| Entity Framework Core 9 | ORM |
| SQLite | მონაცემთა ბაზა (SQL Server-ზე გადასვლა მარტივია) |
| FluentValidation | ვალიდაცია |
| JWT Bearer | Authentication |
| Swashbuckle/Swagger | API დოკუმენტაცია |
| xUnit + Moq + FluentAssertions | Unit Testing |

---

## 🚀 გაშვების ინსტრუქცია

### წინაპირობები

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Git

### 1. პროექტის clone

```bash
git clone https://github.com/YOUR_USERNAME/LoanManagement.git
cd LoanManagement
```

### 2. პროექტის build

```bash
dotnet build
```

### 3. API-ის გაშვება

```bash
dotnet run --project src/LoanManagement.API
```

API ხელმისაწვდომია: **http://localhost:5000**  
Swagger UI: **http://localhost:5000** (root-ზე)

> **შენიშვნა:** პირველი გაშვებისას SQLite ბაზა ავტომატურად იქმნება — migration-ები საჭირო არ არის.

---

## 🔑 Authentication

ყველა endpoint (გარდა `/api/auth/login`-ის) მოითხოვს JWT ტოკენს.

**Demo მომხმარებლები:**

| Username | Password |
|---|---|
| admin | admin123 |
| user | user123 |

**ტოკენის მიღება:**

```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "admin123"
}
```

Swagger-ში: დააჭირეთ **Authorize** ღილაკს და შეიყვანეთ `Bearer {token}`.

---

## 📋 API Endpoints

### Auth
| Method | Path | Description |
|---|---|---|
| POST | `/api/auth/login` | JWT ტოკენის მიღება |

### Customers
| Method | Path | Description |
|---|---|---|
| POST | `/api/customers` | ახალი მომხმარებლის შექმნა |
| GET | `/api/customers/loans?customerId={id}` | მომხმარებლის სესხების ისტორია |

### Loans
| Method | Path | Description |
|---|---|---|
| POST | `/api/loans/CreateApplication` | სესხის განაცხადი |
| GET | `/api/loans/{id}` | სესხის სტატუსი |

### Payments
| Method | Path | Description |
|---|---|---|
| POST | `/api/payments` | გადახდის განხორციელება |

---

## 📊 ბიზნეს ლოგიკა

### სესხის დამტკიცება
- `CreditScore < 300` → **Rejected**
- `CreditScore >= 300` + `ასაკი >= 18` → **Approved**

### PMT ფორმულა
```
M = P × [r(1+r)^n] / [(1+r)^n - 1]
P = თანხა | r = თვიური საპროცენტო | n = თვეების რაოდენობა
```
საპროცენტო განაკვეთი: **12% წლიური** (1% თვიური)

### სესხის Lifecycle
`Pending → Approved/Rejected → (გადახდებით) Closed`

### Soft Delete
ყველა entity-ს აქვს `IsDeleted` ველი. წაშლა ფიზიკური არ ხდება.

---

## 🧪 ტესტების გაშვება

```bash
dotnet test
```

---

## 🔧 SQL Server-ზე გადასვლა

`appsettings.json`-ში შეცვალეთ connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=LoanManagement;Trusted_Connection=True;"
  }
}
```

`LoanManagement.Infrastructure.csproj`-ში:
- ამოიღეთ `Microsoft.EntityFrameworkCore.Sqlite`
- დაამატეთ `Microsoft.EntityFrameworkCore.SqlServer`

`ServiceExtensions.cs`-ში:
```csharp
opt.UseSqlServer(config.GetConnectionString("DefaultConnection"))
```

---

## 📁 პროექტის სტრუქტურა (დეტალური)

```
Domain Layer
├── Entities/    Customer, Loan, Payment, LoanSchedule
├── Enums/       LoanStatus (Pending/Approved/Rejected/Closed/Overdue)
└── Interfaces/  ICustomerRepository, ILoanRepository, IPaymentRepository, ILoanScheduleRepository

Application Layer
├── Services/    LoanService, PaymentService, CustomerService, AuthService
├── DTOs/        Request/Response records
├── Validators/  FluentValidation validators
├── Interfaces/  ILoanService, IPaymentService, ICustomerService, IAuthService
└── Exceptions/  NotFoundException, ValidationException, BusinessRuleException, DuplicateException

Infrastructure Layer
├── Data/        AppDbContext (EF Core + SQLite)
└── Repositories/ Concrete implementations with soft-delete query filters

API Layer
├── Controllers/ LoansController, PaymentsController, CustomersController, AuthController
├── Middleware/  GlobalExceptionMiddleware, ValidationFilter
└── Extensions/  ServiceExtensions (DI registration, JWT, Swagger)
```
