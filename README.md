# Book-Manager

A C# WPF desktop application for managing a collection of books. The project is based on an existing sample application and focuses on refactoring its code-behind implementation to follow the MVVM pattern using CommunityToolkit.Mvvm.

## Features

- View books in a DataGrid, with three sample books loaded at startup.
- Add, update and delete books (title, author, ISBN and publication year).
- Select a book to populate the input form.
- Validate form input, display feedback and confirm deletions.
- Clear the form and reset the selection.

Books are stored in memory. Changes are not persisted when the application is closed.

## Design Decisions

- **MVVM:** Separates the user interface, application logic and data model.
- **CommunityToolkit.Mvvm:** Uses `ObservableObject` and source generators for `[ObservableProperty]` and `[RelayCommand]` to reduce repetitive code.
- **Data Binding:** Connects the ViewModel to the UI without directly accessing UI controls for CRUD operations.
- **Dependency Injection:** Passes the repository and message service into the ViewModel through its constructor.
- **Repository Pattern:** Separates book management from the ViewModel.
- **Message Service:** Abstracts WPF dialogs behind an interface, keeping the ViewModel independent of WPF-specific message boxes.

## Running the Application

Requirements: Windows and the .NET 10 SDK.

Open a terminal in the directory containing `BookManager.csproj` and run:

```powershell
dotnet run
```

Alternatively, open `BookManager.slnx` in Visual Studio with the .NET desktop development workload installed and press F5.
