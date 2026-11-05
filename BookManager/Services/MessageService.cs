using System.Windows;

namespace BookManager.Services
{
    internal class MessageService : IMessageService
    {
        public bool ShowConfirmation(string message, string messageType)
        {
            return MessageBox.Show(message, messageType, MessageBoxButton.YesNo, MessageBoxImage.Question)
                == MessageBoxResult.Yes;
        }

        public void ShowError(string message, string messageType)
        {
            MessageBox.Show(message, messageType, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public void ShowInformation(string message, string messageType)
        {
            MessageBox.Show(message, messageType, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public void ShowWarning(string message, string messageType)
        {
            MessageBox.Show(message, messageType, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
