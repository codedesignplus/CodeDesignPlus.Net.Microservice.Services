namespace CodeDesignPlus.Net.Microservice.Services.Application.Service.Commands.UpdateController;

/// <summary>
/// Updates the name and the description of a controller.
/// </summary>
/// <param name="IdService">The identifier of the microservice in the catalog. Taken from the route; the value in the body is ignored. <example>3f9a1c2e-7b4d-4e8a-9c1f-2d5e6a7b8c9d</example></param>
/// <param name="IdController">The identifier of the controller in the microservice. Taken from the route; the value in the body is ignored. <example>b7e2d4a1-9c3f-4a5b-8e6d-1f2a3b4c5d6e</example></param>
/// <param name="Name">The name of the controller, without the <c>Controller</c> suffix; the suffix is removed if it is sent. <example>Parking</example></param>
/// <param name="Description">What the controller manages. <example>Parking spots of a residential complex.</example></param>
[DtoGenerator]
public record UpdateControllerCommand(Guid IdService, Guid IdController, string Name, string Description) : ICommand;

public class Validator : AbstractValidator<UpdateControllerCommand>
{
    public Validator()
    {
        RuleFor(x => x.IdService).NotEmpty().NotNull();
        RuleFor(x => x.IdController).NotEmpty().NotNull();
        RuleFor(x => x.Name).NotEmpty().NotNull().MaximumLength(FieldLength.Name);
        RuleFor(x => x.Description).NotEmpty().NotNull().MaximumLength(FieldLength.Description);
    }
}
