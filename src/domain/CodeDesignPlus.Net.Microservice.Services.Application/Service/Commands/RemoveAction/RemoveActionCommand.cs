namespace CodeDesignPlus.Net.Microservice.Services.Application.Service.Commands.RemoveAction;

/// <summary>
/// Removes an action from a controller.
/// </summary>
/// <param name="IdService">The identifier of the microservice. <example>3f9a1c2e-7b4d-4e8a-9c1f-2d5e6a7b8c9d</example></param>
/// <param name="IdController">The identifier of the controller. <example>b7e2d4a1-9c3f-4a5b-8e6d-1f2a3b4c5d6e</example></param>
/// <param name="IdAction">The identifier of the action. <example>c1d2e3f4-a5b6-4c7d-8e9f-0a1b2c3d4e5f</example></param>
[DtoGenerator]
public record RemoveActionCommand(Guid IdService, Guid IdController, Guid IdAction) : ICommand;

public class Validator : AbstractValidator<RemoveActionCommand>
{
    public Validator()
    {
        RuleFor(x => x.IdService).NotEmpty().NotNull();
        RuleFor(x => x.IdController).NotEmpty().NotNull();
        RuleFor(x => x.IdAction).NotEmpty().NotNull();
    }
}
