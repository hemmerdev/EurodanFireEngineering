using Eurodan.WPF.Services;

namespace Eurodan.Tests.Fakes
{
    public class FakeConfirmationService : IConfirmationService
    {
        public bool ConfirmResult { get; set; } = false;
        public bool ConfirmCalled { get; private set; }

        public string? LastMessage { get; private set; }
        public string? LastTitle { get; private set; }

        public bool Confirm(string message, string title = "Confirm action")
        {
            ConfirmCalled = true;
            LastMessage = message;
            LastTitle = title;

            return ConfirmResult;
        }
    }
}
