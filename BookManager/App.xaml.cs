using BookManager.Repository;
using BookManager.Services;
using BookManager.ViewModels;
using System.Windows;

namespace BookManager;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        BookRepository bookRepository = new BookRepository();
        MessageService messageService = new MessageService();

        MainWindowViewModel mainWindowViewModel =
            new MainWindowViewModel(bookRepository, messageService);

        MainWindow mainWindow = new MainWindow(mainWindowViewModel);
        MainWindow = mainWindow;
        mainWindow.Show();
    }
}
