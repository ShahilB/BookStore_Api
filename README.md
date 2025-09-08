# Bookstore API

This is a RESTful API for managing a bookstore, built with ASP.NET Core and Entity Framework Core.

## Features
- Manage books and authors
- CRUD operations for books and authors
- Entity Framework Core for data access
- API endpoints for common bookstore operations

## Technologies Used
- ASP.NET Core
- Entity Framework Core
- SQL Server (default, can be changed)

## Getting Started

### Prerequisites
- .NET 9.0 SDK or later
- SQL Server (or update connection string for another database)

### Setup
1. Clone the repository:
   ```powershell
   git clone <your-repo-url>
   ```
2. Navigate to the project folder:
   ```powershell
   cd BookstoreApi
   ```
3. Restore dependencies:
   ```powershell
   dotnet restore
   ```
4. Apply migrations and update the database:
   ```powershell
   dotnet ef database update
   ```
5. Run the API:
   ```powershell
   dotnet run
   ```

## API Endpoints

### Books
- `GET /api/books` - Get all books
- `GET /api/books/{id}` - Get book by ID
- `POST /api/books` - Add a new book
- `PUT /api/books/{id}` - Update a book
- `DELETE /api/books/{id}` - Delete a book

### Authors
- `GET /api/authors` - Get all authors
- `GET /api/authors/{id}` - Get author by ID
- `POST /api/authors` - Add a new author
- `PUT /api/authors/{id}` - Update an author
- `DELETE /api/authors/{id}` - Delete an author

## Configuration
- Update `appsettings.json` and `appsettings.Development.json` for database connection strings and other settings.

## Screenshots
Screenshots of API requests can be found in the `screenshots` folder.

## License
This project is licensed under the MIT License.
