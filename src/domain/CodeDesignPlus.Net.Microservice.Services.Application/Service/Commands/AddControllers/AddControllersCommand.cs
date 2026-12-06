namespace CodeDesignPlus.Net.Microservice.Services.Application.Service.Commands.AddControllers;

/// <summary>
/// Adds several controllers, with their actions, to a microservice.
/// </summary>
/// <param name="IdService">The identifier of the microservice. <example>3f9a1c2e-7b4d-4e8a-9c1f-2d5e6a7b8c9d</example></param>
/// <param name="Controllers">The controllers to add. Those whose name already exists in the microservice are kept as they are.</param>
[DtoGenerator]
public record AddControllersCommand(Guid IdService, List<ControllerDto> Controllers) : ICommand;

public class Validator : AbstractValidator<AddControllersCommand>
{
    public Validator()
    {
        RuleFor(x => x.IdService).NotEmpty().NotNull();
        RuleFor(x => x.Controllers).NotEmpty();
        RuleForEach(x => x.Controllers).SetValidator(new ControllerDtoValidator());
    }
}

public class ControllerDtoValidator : AbstractValidator<ControllerDto>
{
    public ControllerDtoValidator()
    {
        RuleFor(x => x.Id).NotEmpty().NotNull();
        RuleFor(x => x.Name).NotEmpty().NotNull().MaximumLength(FieldLength.Name);
    }
}