using BeautySalon.Services;
using Xunit;

namespace BeautySalon.Tests;

public class UnitTest1
{
    [Fact]
    public void CorrectPasswordTest()
    {
        var hasher = new PasswordHasher();

        string hash = hasher.Hash("1234");

        bool result = hasher.Verify(hash, "1234");

        Assert.True(result);
    }

    [Fact]
    public void WrongPasswordTest()
    {
        var hasher = new PasswordHasher();

        string hash = hasher.Hash("1234");

        bool result = hasher.Verify(hash, "9999");

        Assert.False(result);
    }
}