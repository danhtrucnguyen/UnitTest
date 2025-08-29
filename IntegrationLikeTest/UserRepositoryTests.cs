using Xunit;
using System.Collections.Generic;

public class UserRepository
{
    private readonly List<string> _db = new List<string>();

    public void AddUser(string username) => _db.Add(username);
    public bool Exists(string username) => _db.Contains(username);
}

public class UserRepositoryTests
{
    [Fact]
    public void AddUser_ShouldPersistUser()
    {
        //fake DB
        var repo = new UserRepository();

        repo.AddUser("alice");

        Assert.True(repo.Exists("alice"));
    }
}
