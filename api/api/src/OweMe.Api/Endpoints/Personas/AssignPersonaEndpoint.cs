using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OweMe.Api.Description;
using OweMe.Api.Identity;
using OweMe.Application.Common;
using OweMe.Application.Personas.Commands.Assign;
using OweMe.Domain.Users;
using Wolverine;

namespace OweMe.Api.Endpoints.Personas;

internal sealed class AssignPersonaEndpoint : IEndpoint
{
    [ExcludeFromCodeCoverage]
    public void MapEndpoint(IEndpointRouteBuilder builder)
    {
        builder.MapPut("/api/personas/{personaId:guid}/assignment", AssignPersona)
            .WithName("AssignPersona")
            .WithDescription("Link a persona you created to a user. A persona can be assigned only once.")
            .WithTags(Tags.Personas)
            .Produces(StatusCodes.Status204NoContent)
            .ProducesExtendedProblem(StatusCodes.Status400BadRequest)
            .ProducesExtendedProblem(StatusCodes.Status403Forbidden)
            .ProducesExtendedProblem(StatusCodes.Status404NotFound)
            .ProducesExtendedProblem(StatusCodes.Status409Conflict)
            .WithStandardProblems()
            .RequireAuthorization(Constants.POLICY_API_SCOPE);
    }

    private static async Task<IResult> AssignPersona(
        [FromRoute] PersonaId personaId,
        [FromBody] AssignPersonaRequest assignPersonaRequest,
        IMessageBus messageBus,
        CancellationToken cancellationToken = default)
    {
        var command = new AssignPersonaCommand
        {
            PersonaId = personaId,
            UserToBeAssigned = assignPersonaRequest.UserId
        };

        try
        {
            var result = await messageBus.InvokeAsync<OneOf<Success, NotFound, Forbidden, Conflict>>(command,
                cancellationToken);
            return result.Match(
                _ => Results.NoContent(),
                notFound => notFound.ToProblem(),
                forbidden => forbidden.ToProblem(),
                conflict => conflict.ToProblem());
        }
        catch (DbUpdateConcurrencyException)
        {
            // The handler's retries ran out: other requests kept changing the persona.
            return new Conflict("The persona was changed by another request. Try again.").ToProblem();
        }
    }

    internal sealed record AssignPersonaRequest(UserId UserId);
}
