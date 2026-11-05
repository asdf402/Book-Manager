namespace BookManager.Services
{
    public interface IMessageService
    {
        void ShowWarning(string message, string messageType);
        void ShowInformation(string message, string messageType);
        void ShowError(string message, string messageType);
        bool ShowConfirmation(string message, string messageType);
    }
}
