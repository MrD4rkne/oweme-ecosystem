using OweMe.Domain.Users;
using Shouldly;

namespace OweMe.Domain.UnitTests;

public sealed class PersonaTests
{
    [Fact]
    public void CanUserAccess_ShouldReturnTrue_WhenUserIdMatches()
    {
        // Arrange
        var creator = NewUserId();
        var userId = NewUserId();
        var persona = CreatePersona(creator);
        persona.Assign(creator, userId);

        // Act
        var result = persona.CanUserAccess(userId);

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void CanUserAccess_ShouldReturnTrue_WhenCreatedByMatchesButLinkedToAnotherUser()
    {
        // Arrange
        var userId = NewUserId();
        var persona = CreatePersona(userId);
        persona.Assign(userId, NewUserId());

        // Act
        var result = persona.CanUserAccess(userId);

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void CanUserAccess_ShouldReturnFalse_WhenUserIdDoesNotMatch()
    {
        // Arrange
        var creator = NewUserId();
        var persona = CreatePersona(creator);
        persona.Assign(creator, NewUserId());

        // Act
        var result = persona.CanUserAccess(NewUserId());

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void CanUserAccess_ShouldReturnTrue_WhenUserIdIsNotSetButCreatedByMatches()
    {
        // Arrange
        var userId = NewUserId();
        var persona = CreatePersona(userId);

        // Act
        var result = persona.CanUserAccess(userId);

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void CanUserAccess_ShouldReturnFalse_WhenUserIdIsNotSetAndCreatedByDoesNotMatch()
    {
        // Arrange
        var persona = CreatePersona(NewUserId());

        // Act
        var result = persona.CanUserAccess(NewUserId());

        // Assert
        result.ShouldBeFalse();
    }

    private static UserId NewUserId() => new(Guid.NewGuid());

    private static Persona CreatePersona(UserId createdBy) => new()
    {
        Id = new PersonaId(Guid.NewGuid()),
        Name = "Test Persona",
        CreatedBy = createdBy
    };
}
