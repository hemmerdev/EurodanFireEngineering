using System.Windows;

namespace Eurodan.WPF.Services
{
    public class MessageBoxConfirmationService : IConfirmationService
    {
        public bool Confirm(string message, string title)
        {
            var result = MessageBox.Show(
                message,
                title,
                MessageBoxButton.YesNo,
                MessageBoxImage.Question,
                MessageBoxResult.No);
            return result == MessageBoxResult.Yes;
        }
    }
}
