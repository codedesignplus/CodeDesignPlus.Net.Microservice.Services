namespace CodeDesignPlus.Net.Microservice.Services.Application.Service.Commands.RemoveController;

/// <summary>
/// Removes a controller and its actions from a microservice.
/// </summary>
/// <param name="IdService">The identifier of the microservice. <example>3f9a1c2e-7b4d-4e8a-9c1f-2d5e6a7b8c9d</example></param>
/// <param name="IdController">The identifier of the controller. <example>b7e2d4a1-9c3f-4a5b-8e6d-1f2a3b4c5d6e</example></param>
[DtoGenerator]
public record RemoveControllerCommand(Guid IdService, Guid IdController) : ICommand;

public class Validator : AbstractValidator<RemoveControllerCommand>
{
    public Validator()
    {
        RuleFor(x => x.IdService).NotEmpty().NotNull();
        RuleFor(x => x.IdController).NotEmpty().NotNull();
    }
}
