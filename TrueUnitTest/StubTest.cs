using Xunit;
namespace PaymentApp;
public interface IUserRepository
{
    string GetUserRole(string username);
}

public class AuthService
{
    private readonly IUserRepository _repo;
    public AuthService(IUserRepository repo) => _repo = repo;

    public bool IsAdmin(string username) => _repo.GetUserRole(username) == "Admin";
}

public class StubUserRepository : IUserRepository
{
    public void Add(string username)
    {
        
    }

    public bool Exists(string username)
    {
        
        return false;
    }

    public string GetUserRole(string username)
    {
        if (username == "alice") return "Admin";
        return "User";
    }
}

public class AuthServiceTests
{
    [Fact]
    public void IsAdmin_ShouldReturnTrue_ForAdminUser()
    {
        // Arrange (Stub cung cấp dữ liệu giả định)
        var repo = new StubUserRepository();
        var service = new AuthService(repo);

        // Act
        var result = service.IsAdmin("alice");

        // Assert
        Assert.True(result);
    }
}
