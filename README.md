# Library System – Web API Assignment (Project 2)

A library management system built with ASP.NET Core 10 Web API + EF Core (SQL Server),
mapping the relationships between **Books**, **Authors** and **Borrowers**.

## ▶ How to run (just press F5)
1. Open `LibrarySystem.slnx` in **Visual Studio 2026** (or VS 2022 17.14+ with the .NET 10 SDK).
2. Press **F5** → Swagger opens.
3. On the first run the app automatically creates the databases `DEPI_LibrarySystem` and
   `DEPI_LibrarySystem_Auth` (EF Core migrations) and inserts sample data from `Data/Seeding/*.json`.

> The connection strings use **SQL Server LocalDB** – `(localdb)\MSSQLLocalDB` – installed with Visual Studio.
> Using a full SQL Server? Change `Server=(localdb)\\MSSQLLocalDB` to `Server=.` in `appsettings.json`.

### Testing POST / PUT / DELETE
GET endpoints are public. Write endpoints need a JWT:
1. `POST /api/Account/register` → `{ "fullName": "Test User", "email": "test@example.com", "password": "Pa$$w0rd" }`
2. `POST /api/Account/login` → copy `value.token`
3. Click **Authorize** in Swagger and paste the token.

## 🗄 Entities & Relationships

| Entity | Properties | Relationships |
|---|---|---|
| **Book** | Id, Title, ISBN, AuthorId | Many-to-One with Author · Many-to-Many with Borrower (through Loan) |
| **Author** | Id, Name, BirthDate | One-to-Many with Book |
| **Borrower** | Id, Name, MembershipDate | Many-to-Many with Book (through Loan) |
| **Loan** | BookId, BorrowerId, LoanDate, ReturnDate | Join table – composite key `(BookId, BorrowerId, LoanDate)` |

```mermaid
erDiagram
    Author ||--o{ Book : "writes (1 - M)"
    Book ||--o{ Loan : "is loaned"
    Borrower ||--o{ Loan : "borrows"
    Author { int Id PK  string Name  date BirthDate }
    Book { int Id PK  string Title  string ISBN  int AuthorId FK }
    Borrower { int Id PK  string Name  date MembershipDate }
    Loan { int BookId PK, FK  int BorrowerId PK, FK  datetime LoanDate PK  datetime ReturnDate "nullable" }
```

**Fluent API mapping**
- One-to-Many: `HasOne(b => b.Author).WithMany(a => a.Books).HasForeignKey(b => b.AuthorId)`
- Many-to-Many: `Loan` join entity → `HasKey(l => new { l.BookId, l.BorrowerId, l.LoanDate })`,
  `HasOne(l => l.Book).WithMany(b => b.Loans)` and `HasOne(l => l.Borrower).WithMany(b => b.Loans)`
- `LoanDate` is part of the key so the same borrower can borrow the same book again later.

**DB diagram screenshot:** SSMS → `(localdb)\MSSQLLocalDB` → `DEPI_LibrarySystem` → Database Diagrams →
New Database Diagram → add `Authors`, `Books`, `Borrowers`, `Loans` → screenshot.

## 📋 Endpoints

| Resource | Endpoints |
|---|---|
| Account | `POST /api/Account/register`, `POST /api/Account/login` |
| Authors | `GET /api/Authors` (paging + search), `GET /api/Authors/{id}` (with books), `POST`, `PUT /{id}`, `DELETE /{id}` |
| Books | `GET /api/Books` (paging, search by title/ISBN, filter by authorId), `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| Borrowers | `GET /api/Borrowers`, `GET /api/Borrowers/{id}` (with loans), `POST`, `PUT /{id}`, `DELETE /{id}` |
| Loans | `GET /api/Loans?bookId=&borrowerId=&activeOnly=`, `POST /api/Loans/borrow`, `PUT /api/Loans/return` |

**Business rules:** a book can't be borrowed while it is on loan · ISBN must be unique · an author with books
can't be deleted · a book on loan / a borrower with active loans can't be deleted · birth dates must be in the past.

## 🧱 Architecture
```
Controllers  → BaseApiController (filters + Result → HTTP status)
Services     → business rules, return GenericResult<T> / Result
Repositories → GenericRepository<T> + LoanRepository (composite key)
Data         → ApplicationDbContext, Configurations (Fluent API), Interceptors (soft delete / audit),
               Migrations, Seeding (JSON)
Dtos         → Request / Response models with validation
Helper       → AutoMapper profile
Middlewares / Filters / Errors → logging, timing, exception handling
```
