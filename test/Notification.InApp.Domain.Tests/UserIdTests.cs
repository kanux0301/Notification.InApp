using FluentAssertions;
using Notification.InApp.Domain.ValueObjects;
using Xunit;

namespace Notification.InApp.Domain.Tests;

public class UserIdTests
{
    [Fact]
    public void Create_WithValidUserId_ShouldSucceed()
    {
        // Arrange
        var value = "user-123";

        // Act
        var userId = UserId.Create(value);

        // Assert
        userId.Value.Should().Be("user-123");
    }

    [Fact]
    public void Create_ShouldTrimWhitespace()
    {
        // Arrange
        var value = "  user-123  ";

        // Act
        var userId = UserId.Create(value);

        // Assert
        userId.Value.Should().Be("user-123");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyValue_ShouldThrow(string? value)
    {
        // Arrange & Act
        var act = () => UserId.Create(value!);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void ToString_ShouldReturnValue()
    {
        // Arrange
        var userId = UserId.Create("user-123");

        // Act
        var result = userId.ToString();

        // Assert
        result.Should().Be("user-123");
    }

    [Fact]
    public void Equals_WithSameValue_ShouldBeEqual()
    {
        // Arrange
        var userId1 = UserId.Create("user-123");
        var userId2 = UserId.Create("user-123");

        // Act & Assert
        userId1.Should().Be(userId2);
    }

    [Fact]
    public void Equals_WithDifferentValue_ShouldNotBeEqual()
    {
        // Arrange
        var userId1 = UserId.Create("user-123");
        var userId2 = UserId.Create("user-456");

        // Act & Assert
        userId1.Should().NotBe(userId2);
    }
}
