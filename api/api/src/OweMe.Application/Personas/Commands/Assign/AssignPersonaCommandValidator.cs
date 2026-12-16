using FluentValidation;

namespace OweMe.Application.Personas.Commands.Assign;

public sealed class AssignPersonaCommandValidator : AbstractValidator<AssignPersonaCommand>
{
    public AssignPersonaCommandValidator()
    {
        RuleFor(x => x.PersonaId)
            .NotEmpty()
            .WithMessage("Persona id is required.");

        RuleFor(x => x.UserToBeAssigned)
            .NotEmpty()
            .WithMessage("User id is required.");
    }
}
