using FluentAssertions;
using Notification.InApp.Domain.ValueObjects;
using Xunit;

namespace Notification.InApp.Domain.Tests;

public class NotificationContentTests
{
    [Fact]
    public void Create_WithValidTitleAndBody_ShouldSucceed()
    {
        // Arrange
        var title = "Test Title";
        var body = "Test Body";

        // Act
        var content = NotificationContent.Create(title, body);

        // Assert
        content.Title.Should().Be("Test Title");
        content.Body.Should().Be("Test Body");
    }

    [Fact]
    public void Create_ShouldTrimWhitespace()
    {
        // Arrange
        var title = "  Test Title  ";
        var body = "  Test Body  ";

        // Act
        var content = NotificationContent.Create(title, body);

        // Assert
        content.Title.Should().Be("Test Title");
        content.Body.Should().Be("Test Body");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyTitle_ShouldThrow(string? title)
    {
        // Arrange
        var body = "Valid body";

        // Act
        var act = () => NotificationContent.Create(title!, body);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyBody_ShouldThrow(string? body)
    {
        // Arrange
        var title = "Valid title";

        // Act
        var act = () => NotificationContent.Create(title, body!);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_WithTitleExceedingMaxLength_ShouldThrow()
    {
        // Arrange
        var title = new string('A', NotificationContent.MaxTitleLength + 1);
        var body = "Valid body";

        // Act
        var act = () => NotificationContent.Create(title, body);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_WithBodyExceedingMaxLength_ShouldThrow()
    {
        // Arrange
        var title = "Valid title";
        var body = new string('B', NotificationContent.MaxBodyLength + 1);

        // Act
        var act = () => NotificationContent.Create(title, body);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_WithTitleAtMaxLength_ShouldSucceed()
    {
        // Arrange
        var title = new string('A', NotificationContent.MaxTitleLength);
        var body = "Valid body";

        // Act
        var content = NotificationContent.Create(title, body);

        // Assert
        content.Title.Length.Should().Be(NotificationContent.MaxTitleLength);
    }

    [Fact]
    public void Equals_WithSameValues_ShouldBeEqual()
    {
        // Arrange
        var content1 = NotificationContent.Create("Title", "Body");
        var content2 = NotificationContent.Create("Title", "Body");

        // Act & Assert
        content1.Should().Be(content2);
    }
}
