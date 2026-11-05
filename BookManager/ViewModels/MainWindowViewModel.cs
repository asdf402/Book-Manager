using BookManager.Models;
using BookManager.Repository;
using BookManager.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows;

namespace BookManager.ViewModels;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindowViewModel : ObservableObject
{
    private readonly BookRepository _repository;
    private readonly IMessageService _messageService;

    public ObservableCollection<Book> BooksDataGrid { get; } = new();

    // generates the get and set logic automatically
    [ObservableProperty]
    // if SelectedBook changes notifies the relycommand of UpdateButton_Click
    [NotifyCanExecuteChangedFor(nameof(UpdateButton_ClickCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteButton_ClickCommand))]
    public partial Book? SelectedBook { get; set; }

    [ObservableProperty]
    public partial string TitleTextBox { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string AuthorTextBox { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ISBNTextBox { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string YearTextBox { get; set; } = string.Empty;

    public event Action<string>? FocusRequested;

    public MainWindowViewModel(BookRepository repository, IMessageService messageService)
    {
        _repository = repository;
        _messageService = messageService;
        LoadBooks();
    }

    private void LoadBooks()
    {
        BooksDataGrid.Clear();

        foreach (Book book in _repository.GetAllBooks())
        {
            BooksDataGrid.Add(book);
        }
    }

    // shows the selected book in the input form
    // mvvm toolkit recognises the methods name and automatically calls it when selectedbook changes.
    // value is the selected book
    partial void OnSelectedBookChanged(Book? value)
    {
        if (value != null)
        {
            TitleTextBox = value.Title;
            AuthorTextBox = value.Author ?? string.Empty;
            ISBNTextBox = value.ISBN ?? string.Empty;
            YearTextBox = value.PublicationYear.ToString() ?? string.Empty;
        }
    }

    // determens if a book is selected
    private bool CanModifyBook()
    {
        return SelectedBook != null;
    }

    // replaces the click event handler
    [RelayCommand]
    private void AddButton_Click()
    {
        if (ValidateInput())
        {
            Book newBook = new()
            {
                Title = TitleTextBox.Trim(),
                Author = AuthorTextBox.Trim(),
                ISBN = ISBNTextBox.Trim(),
                PublicationYear = int.Parse(YearTextBox.Trim())
            };

            _repository.AddBook(newBook);
            LoadBooks();
            ClearForm();
            _messageService.ShowInformation("Book added successfully!", "Success");
        }
    }

    // checks if a book is selected and only allow execution if true
    [RelayCommand(CanExecute = nameof(CanModifyBook))]
    private void UpdateButton_Click()
    {
        if (SelectedBook == null)
        {
            _messageService.ShowWarning("Please select a book to update.", "Warning");
            return;
        }

        if (ValidateInput())
        {
            Book updatedBook = new()
            {
                Id = SelectedBook.Id,
                Title = TitleTextBox.Trim(),
                Author = AuthorTextBox.Trim(),
                ISBN = ISBNTextBox.Trim(),
                PublicationYear = int.Parse(YearTextBox.Trim())
            };

            if (_repository.UpdateBook(updatedBook))
            {
                LoadBooks();
                ClearForm();
                _messageService.ShowInformation("Book updated successfully!", "Success");
            }
            else
            {
                _messageService.ShowError("Failed to update book.", "Error");
            }
        }
    }

    // checks if a book is selected and only allow execution if true
    [RelayCommand(CanExecute = nameof(CanModifyBook))]
    private void DeleteButton_Click()
    {
        if (SelectedBook == null)
        {
            _messageService.ShowWarning("Please select a book to delete.", "Warning");
            return;
        }

        var result = _messageService.ShowConfirmation($"Are you sure you want to delete '{SelectedBook.Title}'?", "Confirm Delete");

        if (result)
        {
            if (_repository.DeleteBook(SelectedBook.Id))
            {
                LoadBooks();
                ClearForm();
                _messageService.ShowInformation("Book deleted successfully!", "Success");
            }
            else
            {
                _messageService.ShowError("Failed to delete book.", "Error");
            }
        }
    }

    // replaces the click event handler
    [RelayCommand]
    private void ClearButton_Click()
    {
        ClearForm();
    }

    // the buttons schould automatically update because of the selectedbook changed value
    private void ClearForm()
    {
        TitleTextBox = string.Empty;
        AuthorTextBox = string.Empty;
        ISBNTextBox = string.Empty;
        YearTextBox = string.Empty;
        SelectedBook = null;
    }

    private bool ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(TitleTextBox))
        {
            _messageService.ShowWarning("Please enter a title.", "Validation Error");
            FocusRequested?.Invoke("TitleInput");
            return false;
        }

        if (string.IsNullOrWhiteSpace(AuthorTextBox))
        {
            _messageService.ShowWarning("Please enter an author.", "Validation Error");
            FocusRequested?.Invoke("AuthorInput");
            return false;
        }

        if (string.IsNullOrWhiteSpace(ISBNTextBox))
        {
            _messageService.ShowWarning("Please enter an ISBN.", "Validation Error");
            FocusRequested?.Invoke("ISBNInput");
            return false;
        }

        if (string.IsNullOrWhiteSpace(YearTextBox) || !int.TryParse(YearTextBox, out int year) || year < 1000 || year > 9999)
        {
            _messageService.ShowWarning("Please enter a valid publication year (1000-9999).", "Validation Error");
            FocusRequested?.Invoke("YearInput");
            return false;
        }

        return true;
    }
}
