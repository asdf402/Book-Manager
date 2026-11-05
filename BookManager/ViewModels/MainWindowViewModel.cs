using BookManager.Models;
using BookManager.Repository;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BookManager.ViewModels;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindowViewModel : ObservableObject
{
    private readonly BookRepository _repository;

    public ObservableCollection<Book> BooksDataGrid { get; } = new();

    // generates the get and set logic automatically
    [ObservableProperty]
    public partial Book? SelectedBook { get; set; }

    [ObservableProperty]
    public partial string TitleTextBox { get; set; }

    [ObservableProperty]
    public partial string AuthorTextBox { get; set; }

    [ObservableProperty]
    public partial string ISBNTextBox { get; set; }

    [ObservableProperty]
    public partial string YearTextBox { get; set; }

    public MainWindowViewModel()
    {
        _repository = new BookRepository();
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

    private void BooksDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        SelectedBook = BooksDataGrid.SelectedItem as Book;

        if (SelectedBook != null)
        {
            TitleTextBox = SelectedBook.Title;
            AuthorTextBox = SelectedBook.Author;
            ISBNTextBox = SelectedBook.ISBN;
            YearTextBox = SelectedBook.PublicationYear.ToString();

            UpdateButton.IsEnabled = true;
            DeleteButton.IsEnabled = true;
        }
        else
        {
            UpdateButton.IsEnabled = false;
            DeleteButton.IsEnabled = false;
        }
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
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
            MessageBox.Show("Book added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void UpdateButton_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedBook == null)
        {
            MessageBox.Show("Please select a book to update.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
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
                MessageBox.Show("Book updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Failed to update book.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedBook == null)
        {
            MessageBox.Show("Please select a book to delete.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var result = MessageBox.Show($"Are you sure you want to delete '{SelectedBook.Title}'?",
                                    "Confirm Delete",
                                    MessageBoxButton.YesNo,
                                    MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            if (_repository.DeleteBook(SelectedBook.Id))
            {
                LoadBooks();
                ClearForm();
                MessageBox.Show("Book deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Failed to delete book.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        ClearForm();
    }

    private void ClearForm()
    {
        TitleTextBox = string.Empty;
        AuthorTextBox = string.Empty;
        ISBNTextBox = string.Empty;
        YearTextBox = string.Empty;
        BooksDataGrid.SelectedItem = null;
        SelectedBook = null;
        UpdateButton.IsEnabled = false;
        DeleteButton.IsEnabled = false;
    }

    private bool ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(TitleTextBox))
        {
            MessageBox.Show("Please enter a title.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            TitleTextBox.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(AuthorTextBox))
        {
            MessageBox.Show("Please enter an author.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            AuthorTextBox.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(ISBNTextBox))
        {
            MessageBox.Show("Please enter an ISBN.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            ISBNTextBox.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(YearTextBox) || !int.TryParse(YearTextBox, out int year) || year < 1000 || year > 9999)
        {
            MessageBox.Show("Please enter a valid publication year (1000-9999).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            YearTextBox.Focus();
            return false;
        }

        return true;
    }
}
