using TaskManipulator.Infraestructure.Security;

namespace TaskManipulator.Tests;

public sealed class PasswordHarsherTests
{
    private const string Pepper = "test-only-pepper-not-for-production";

    [Fact]
    public void VerifyPassword_AcceptsCorrectPassword_AndRejectsWrongPassword()
    {
        var (salt, hash) = PasswordHarsher.HashPassword("Senha#123A", Pepper);

        Assert.True(PasswordHarsher.VerifyPassword("Senha#123A", Pepper, salt, hash));
        Assert.False(PasswordHarsher.VerifyPassword("Outra#123A", Pepper, salt, hash));
    }

    [Fact]
    public void HashPassword_GeneratesUniqueSalt()
    {
        var first = PasswordHarsher.HashPassword("Senha#123A", Pepper);
        var second = PasswordHarsher.HashPassword("Senha#123A", Pepper);

        Assert.NotEqual(first.Salt, second.Salt);
        Assert.NotEqual(first.Hash, second.Hash);
    }
}
