using System.Collections.Generic;
using Xunit;

public interface IUserRepository
{
    void Add(string username);
    bool Exists(string username);
}

public class InMemoryUserRepository : IUserRepository // Fake DB
{
    private readonly HashSet<string> _users = new HashSet<string>();
    public void Add(string username) => _users.Add(username);
    public bool Exists(string username) => _users.Contains(username);
}

public class UserService
{
    private readonly IUserRepository _repo;
    public UserService(IUserRepository repo) => _repo = repo;

    public void Register(string username)
    {
        if (!_repo.Exists(username))
            _repo.Add(username);
    }
}

public class UserServiceTests
{
    [Fact]
    public void Register_ShouldAddUser_WhenNotExists()
    {
        // Arrange
        var fakeRepo = new InMemoryUserRepository();
        var service = new UserService(fakeRepo);

        // Act
        service.Register("alice");

        // Assert
        Assert.True(fakeRepo.Exists("alice"));
    }
}
