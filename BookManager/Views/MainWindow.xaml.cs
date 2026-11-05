using BookManager.Models;
using BookManager.Repository;
using System.Windows;
using System.Windows.Controls;

namespace BookManager;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly BookRepository _repository;
    private Book? _selectedBook;

    public MainWindow()
    {
        InitializeComponent();
        _repository = new BookRepository();
        LoadBooks();
    }

    private void LoadBooks()
    {
        BooksDataGrid.ItemsSource = null;
        BooksDataGrid.ItemsSource = _repository.GetAllBooks();
    }

    private void BooksDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selectedBook = BooksDataGrid.SelectedItem as Book;
        
        if (_selectedBook != null)
        {
            TitleTextBox.Text = _selectedBook.Title;
            AuthorTextBox.Text = _selectedBook.Author;
            ISBNTextBox.Text = _selectedBook.ISBN;
            YearTextBox.Text = _selectedBook.PublicationYear.ToString();
            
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
                Title = TitleTextBox.Text.Trim(),
                Author = AuthorTextBox.Text.Trim(),
                ISBN = ISBNTextBox.Text.Trim(),
                PublicationYear = int.Parse(YearTextBox.Text.Trim())
            };
            
            _repository.AddBook(newBook);
            LoadBooks();
            ClearForm();
            MessageBox.Show("Book added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void UpdateButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedBook == null)
        {
            MessageBox.Show("Please select a book to update.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        
        if (ValidateInput())
        {
            Book updatedBook = new()
            {
                Id = _selectedBook.Id,
                Title = TitleTextBox.Text.Trim(),
                Author = AuthorTextBox.Text.Trim(),
                ISBN = ISBNTextBox.Text.Trim(),
                PublicationYear = int.Parse(YearTextBox.Text.Trim())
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
        if (_selectedBook == null)
        {
            MessageBox.Show("Please select a book to delete.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        
        var result = MessageBox.Show($"Are you sure you want to delete '{_selectedBook.Title}'?", 
                                    "Confirm Delete", 
                                    MessageBoxButton.YesNo, 
                                    MessageBoxImage.Question);
        
        if (result == MessageBoxResult.Yes)
        {
            if (_repository.DeleteBook(_selectedBook.Id))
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
        TitleTextBox.Text = string.Empty;
        AuthorTextBox.Text = string.Empty;
        ISBNTextBox.Text = string.Empty;
        YearTextBox.Text = string.Empty;
        BooksDataGrid.SelectedItem = null;
        _selectedBook = null;
        UpdateButton.IsEnabled = false;
        DeleteButton.IsEnabled = false;
    }

    private bool ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
        {
            MessageBox.Show("Please enter a title.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            TitleTextBox.Focus();
            return false;
        }
        
        if (string.IsNullOrWhiteSpace(AuthorTextBox.Text))
        {
            MessageBox.Show("Please enter an author.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            AuthorTextBox.Focus();
            return false;
        }
        
        if (string.IsNullOrWhiteSpace(ISBNTextBox.Text))
        {
            MessageBox.Show("Please enter an ISBN.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            ISBNTextBox.Focus();
            return false;
        }
        
        if (string.IsNullOrWhiteSpace(YearTextBox.Text) || !int.TryParse(YearTextBox.Text, out int year) || year < 1000 || year > 9999)
        {
            MessageBox.Show("Please enter a valid publication year (1000-9999).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            YearTextBox.Focus();
            return false;
        }
        
        return true;
    }
}