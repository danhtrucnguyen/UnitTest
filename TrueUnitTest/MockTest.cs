using Moq;
using Xunit;
namespace PaymentApp;
public interface IEmailSender
{
    void Send(string to, string content);
}

public class NotificationService
{
    private readonly IEmailSender _emailSender;
    public NotificationService(IEmailSender emailSender) => _emailSender = emailSender;

    public void Notify(string user, string message)
    {
        _emailSender.Send(user, message);
    }
}

public class NotificationServiceTests
{
    [Fact]
    public void Notify_ShouldCallEmailSender()
    {
        // Arrange
        var mockEmail = new Mock<IEmailSender>();
        var service = new NotificationService(mockEmail.Object);

        // Act
        service.Notify("alice@example.com", "Hello Alice!");

        // Assert (verify behavior)
        mockEmail.Verify(e => e.Send("alice@example.com", "Hello Alice!"), Times.Once);
    }
}
