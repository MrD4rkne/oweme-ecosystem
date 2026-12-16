using OweMe.Domain.Users;

namespace OweMe.Application.Personas.Commands.Assign;

public sealed record AssignPersonaCommand
{
    public required PersonaId PersonaId { get; init; }
    public required UserId UserToBeAssigned { get; init; }
}