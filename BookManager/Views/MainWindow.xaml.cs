using BookManager.Repository;
using BookManager.ViewModels;
using System.Windows;

namespace BookManager;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel(new BookRepository());
    }
}