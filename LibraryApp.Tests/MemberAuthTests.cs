namespace LibraryApp.Tests;

using LibraryApp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public sealed class MemberAuthTests
{
    [TestMethod]
    public void Constructor_WithPassword_AllowsVerificationOfThatPassword()
    {
        // Arrange
        string correctPassword = "correct horse battery";
        var member = new Member("John Doe", 1, correctPassword);

        // Act
        bool result = member.VerifyPassword(correctPassword);

        // Assert
        Assert.IsTrue(result);
        Assert.IsNotNull(member.HashedPassword);
        Assert.IsNotNull(member.Salt);
        Assert.AreNotEqual(correctPassword, member.HashedPassword);
        Assert.AreNotEqual(correctPassword, member.Salt);
    }

    [TestMethod]
    public void VerifyPassword_ReturnsFalse_WhenPasswordDoesNotMatch()
    {
        // Arrange
        var member = new Member("John Doe", 1, "correct horse battery");

        // Act
        bool result = member.VerifyPassword("another valid password");

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void VerifyPassword_ThrowsArgumentException_WhenPasswordIsNullOrWhitespace()
    {
        // Arrange
        var member = new Member("John Doe", 1, "correct horse battery");

        // Act and Assert
        Assert.Throws<ArgumentException>(() => member.VerifyPassword(""));
        Assert.Throws<ArgumentException>(() => member.VerifyPassword("   "));
        Assert.Throws<ArgumentException>(() => member.VerifyPassword(null!));
    }

    [TestMethod]
    public void VerifyPassword_ThrowsArgumentException_WhenPasswordIsShorterThanEightCharacters()
    {
        // Arrange
        var member = new Member("John Doe", 1, "correct horse battery");

        // Act and Assert
        Assert.ThrowsExactly<ArgumentException>(() => member.VerifyPassword("short7"));
    }
}
