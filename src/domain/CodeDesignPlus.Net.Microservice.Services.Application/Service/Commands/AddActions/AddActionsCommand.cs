using FluentValidation.Validators;

namespace CodeDesignPlus.Net.Microservice.Services.Application.Service.Commands.AddActions;

/// <summary>
/// Adds several actions to a controller of a microservice.
/// </summary>
/// <param name="IdService">The identifier of the microservice. <example>3f9a1c2e-7b4d-4e8a-9c1f-2d5e6a7b8c9d</example></param>
/// <param name="IdController">The identifier of the controller. <example>b7e2d4a1-9c3f-4a5b-8e6d-1f2a3b4c5d6e</example></param>
/// <param name="Controller">The name of the controller, used to find it when the identifier is not known. <example>Parking</example></param>
/// <param name="Actions">The actions to add. Those whose name already exists in the controller are kept as they are.</param>
[DtoGenerator]
public record AddActionsCommand(Guid IdService, Guid IdController, string Controller, List<ActionDto> Actions) : ICommand;

public class Validator : AbstractValidator<AddActionsCommand>
{
    public Validator()
    {
        RuleFor(x => x.IdService).NotEmpty().NotNull();
        RuleFor(x => x.IdController).NotEmpty().NotNull();
        RuleFor(x => x.Controller).NotEmpty().NotNull();
        RuleFor(x => x.Actions).NotEmpty();
        RuleForEach(x => x.Actions).SetValidator(new ActionDtoValidator());
    }
}

public class ActionDtoValidator : AbstractValidator<ActionDto>
{
    public ActionDtoValidator()
    {
        RuleFor(x => x.Id).NotEmpty().NotNull();
        RuleFor(x => x.Name).NotEmpty().NotNull().MaximumLength(FieldLength.Name);
        RuleFor(x => x.HttpMethod).NotEqual(Domain.Enums.HttpMethod.None);
    }
}