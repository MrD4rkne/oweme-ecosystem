using Microsoft.EntityFrameworkCore;
using OweMe.Application.Common;
using Wolverine.Attributes;

namespace OweMe.Application.Personas.Commands.Assign;

public static class AssignPersonaCommandHandler
{
    [RetryNow(typeof(DbUpdateConcurrencyException), 50, 100, 250)]
    public static async Task<OneOf<Success, NotFound, Forbidden, Conflict>> Handle(AssignPersonaCommand message,
        IPersonaContext personaContext,
        IUserContext userContext,
        CancellationToken cancellationToken = default)
    {
        var persona = await personaContext.Personas.SingleOrDefaultAsync(p => p.Id == message.PersonaId, cancellationToken);
        if (persona is null || !persona.CanUserAccess(userContext.Id))
        {
            return new NotFound("Persona not found or not accessible.");
        }

        var result = persona.Assign(userContext.Id, message.UserToBeAssigned);
        if (!result.TryPickT0(out var success, out var failure))
        {
            return failure.Match<OneOf<Success, NotFound, Forbidden, Conflict>>(
                notCreator => new Forbidden("Only the persona's creator can assign it."),
                alreadyAssigned => new Conflict("Persona is already assigned."));
        }

        _ = await personaContext.SaveChangesAsync(cancellationToken);
        return success;
    }
}
