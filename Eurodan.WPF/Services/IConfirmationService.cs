namespace Eurodan.WPF.Services
{
    public interface IConfirmationService
    {
        bool Confirm(string message, string title = "Confirm action");
    }
}
