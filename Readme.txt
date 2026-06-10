Bookify API
A simple RESTful API for managing a books collection, built with ASP.NET Core 8 and Entity Framework Core.

Tech Stack
FrameworkASP.NET Core 8ORMEntity Framework Core 9DatabaseSQL ServerAPI DocsSwagger (Swashbuckle)

Project Structure
BookifyAPI/
├── Controllers/
│   └── BooksController.cs      # API endpoints
├── Data/
│   └── ApplicationDbContext.cs # EF Core DbContext
├── DTOs/
│   ├── BookCreateDto.cs        # Input DTO (POST / PUT)
│   └── BookReadDto.cs          # Output DTO
├── Migrations/                 # EF Core migration files
├── Models/
│   └── Book.cs                 # Book entity
├── Repositories/
│   ├── IBookRepository.cs      # Repository interface
│   └── BookRepository.cs       # Repository implementation
├── appsettings.json
└── Program.cs
Architectural Notes

BookCreateDto is used for both POST and PUT requests as a simplified approach suitable for this single-entity scope. In larger projects, a separate BookUpdateDto would be introduced to handle specific update rules or partial updates (PATCH).


Prerequisites

.NET 8 SDK
SQL Server (local or remote)
Visual Studio 2022 or VS Code


Getting Started
1. Clone the repository
bashgit clone https://github.com/your-username/BookifyAPI.git
cd BookifyAPI
2. Configure the database connection
Open appsettings.json and update the connection string if needed:
json"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=BookifyDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
If you're using a named SQL Server instance, replace . with .\SQLEXPRESS or your instance name.
3. Apply migrations
bashdotnet ef database update
This will create the BookifyDb database and the Books table automatically.
4. Run the application
bashdotnet run
5. Open Swagger
Navigate to:
https://localhost:{port}/swagger

API Endpoints
MethodEndpointDescriptionGET/api/booksGet all booksGET/api/books/{id}Get a book by IDPOST/api/booksAdd a new bookPUT/api/books/{id}Update an existing bookDELETE/api/books/{id}Delete a book

Request & Response Examples
POST /api/books
Request Body:
json{
  "title": "Clean Code",
  "author": "Robert C. Martin",
  "price": 29.99
}
Response 201 Created:
json{
  "id": 1,
  "title": "Clean Code",
  "author": "Robert C. Martin",
  "price": 29.99
}
GET /api/books/1
Response 200 OK:
json{
  "id": 1,
  "title": "Clean Code",
  "author": "Robert C. Martin",
  "price": 29.99
}
Response 404 Not Found:
json{
  "message": "Book with Id 1 was not found."
}

Validation Rules
FieldRulesTitleRequired, max 200 charactersAuthorRequired, max 100 charactersPriceRequired, must be greater than 0
Validation errors return 400 Bad Request automatically with clear English messages.

NuGet Packages
PackageVersionMicrosoft.EntityFrameworkCore.SqlServer9.0.13Microsoft.EntityFrameworkCore.Tools9.0.13Swashbuckle.AspNetCore6.6.2