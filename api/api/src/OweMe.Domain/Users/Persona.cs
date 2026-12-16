using OneOf.Types;
using OweMe.Domain.Common;

namespace OweMe.Domain.Users;

/// <summary>
/// Represents a persona in the system.
/// </summary>
/// <remarks>
/// Persona allows to:
/// <list type="bullet">
/// <item> Have multiple personas for a single user. </item>
/// <item> Add expenses for a persona that is not the user themselves (e.g., a friend, a family member, etc.).</item>
/// </list>
/// </remarks>
public sealed class Persona : AuditableEntity
{
    public required PersonaId Id { get; init; }

    public UserId? UserId { get; private set; }

    public required string Name { get; init; }

    public bool CanUserAccess(UserId userId)
    {
        return CreatedBy == userId || UserId == userId;
    }

    public bool IsAssigned => UserId is not null;

    public OneOf<Success, NotCreator, AlreadyAssigned> Assign(UserId requestedBy, UserId assignee)
    {
        if (requestedBy != CreatedBy)
        {
            return new NotCreator();
        }

        if (IsAssigned)
        {
            // Assigning to the same user again is a no-op, so retries and double clicks succeed.
            return UserId == assignee ? new Success() : new AlreadyAssigned();
        }

        UserId = assignee;
        return new Success();
    }
}
