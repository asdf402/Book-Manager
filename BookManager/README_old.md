# Book Manager - WPF Sample Application

A simple WPF desktop application demonstrating CRUD (Create, Read, Update, Delete) operations for managing Book objects without using MVVM or Dependency Injection patterns.

## Features

- **Create**: Add new books to the collection
- **Read**: View all books in a DataGrid
- **Update**: Edit existing book information
- **Delete**: Remove books from the collection with confirmation
- **Validation**: Input validation for all fields

## Technology Stack

- .NET 9.0
- WPF (Windows Presentation Foundation)
- C# 13

## Project Structure

- `Book.cs` - Book entity model
- `BookRepository.cs` - In-memory repository for managing books
- `MainWindow.xaml` - UI layout and design
- `MainWindow.xaml.cs` - Code-behind with CRUD logic

## How to Run

1. Navigate to the project directory:
   ```
   cd WPF/BookManager
   ```

2. Build the project:
   ```
   dotnet build
   ```

3. Run the application:
   ```
   dotnet run
   ```

## Usage

### Adding a Book
1. Fill in the Title, Author, ISBN, and Year fields
2. Click the "Add" button
3. The book will appear in the grid

### Updating a Book
1. Select a book from the grid
2. Modify the fields as needed
3. Click the "Update" button

### Deleting a Book
1. Select a book from the grid
2. Click the "Delete" button
3. Confirm the deletion

### Clearing the Form
Click the "Clear" button to reset all input fields

## Sample Data

The application comes pre-loaded with three sample books

## Notes

- This is a code-first implementation without MVVM or DI patterns
- All data is stored in memory (not persisted to disk)
- The application uses direct code-behind event handlers
- Future enhancements may include MVVM pattern and dependency injection
