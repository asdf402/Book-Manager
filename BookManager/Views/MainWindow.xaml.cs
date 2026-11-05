using BookManager.Repository;
using BookManager.ViewModels;
using BookManager.Services;
using System.Windows;

namespace BookManager;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        MainWindowViewModel mainWindowViewModel =
            new MainWindowViewModel(new BookRepository(), new MessageService());

        DataContext = mainWindowViewModel;
        mainWindowViewModel.FocusRequested += FocusInput;
    }

    private void FocusInput(string inputName)
    {
        switch (inputName)
        {
            case "TitleInput":
                TitleInput.Focus();
                break;

            case "AuthorInput":
                AuthorInput.Focus();
                break;

            case "ISBNInput":
                ISBNInput.Focus();
                break;

            case "YearInput":
                YearInput.Focus();
                break;

            default:
                throw new ArgumentException($"{inputName} is not a textbox");
        }
    }
}