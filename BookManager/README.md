## Design Decisions

The application's functionality and execution remain unchanged after the refactoring. All features and run instructions are still as described in the README.

The application was refactored to follow the **MVVM pattern**, separating the UI, application logic, and data access into different components.

- **CommunityToolkit.Mvvm:** Uses source generators such as `[ObservableProperty]` and `[RelayCommand]` to reduce boilerplate code.
- **Data Binding:** Replaces direct access to UI elements, keeping the ViewModel independent of the View.
- **Dependency Injection:** Provides the `BookRepository` and `MessageService` to the ViewModel.
- **Repository Pattern:** Separates data management from UI logic.
- **MessageService:** Handles user dialogs, keeping WPF-specific `MessageBox` calls out of the ViewModel.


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