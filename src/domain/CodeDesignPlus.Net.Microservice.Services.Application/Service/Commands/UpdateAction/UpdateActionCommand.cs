using CodeDesignPlus.Net.Microservice.Services.Domain.Enums;

namespace CodeDesignPlus.Net.Microservice.Services.Application.Service.Commands.UpdateAction;

/// <summary>
/// Updates the name, the description and the HTTP method of an action.
/// </summary>
/// <param name="IdService">The identifier of the microservice in the catalog. Taken from the route; the value in the body is ignored. <example>3f9a1c2e-7b4d-4e8a-9c1f-2d5e6a7b8c9d</example></param>
/// <param name="IdController">The identifier of the controller in the microservice. Taken from the route; the value in the body is ignored. <example>b7e2d4a1-9c3f-4a5b-8e6d-1f2a3b4c5d6e</example></param>
/// <param name="IdAction">The identifier of the action in the controller. Taken from the route; the value in the body is ignored. <example>c1d2e3f4-a5b6-4c7d-8e9f-0a1b2c3d4e5f</example></param>
/// <param name="Name">The name of the action, as it is in the controller. <example>GetParkingSpots</example></param>
/// <param name="Description">What the action does. <example>Lists the parking spots of a residential complex.</example></param>
/// <param name="HttpMethod">The HTTP method of the action: 1 POST, 2 PUT, 3 DELETE, 4 PATCH, 5 GET. <example>5</example></param>
[DtoGenerator]
public record UpdateActionCommand(Guid IdService, Guid IdController, Guid IdAction, string Name, string Description, Domain.Enums.HttpMethod HttpMethod) : ICommand;

public class Validator : AbstractValidator<UpdateActionCommand>
{
    public Validator()
    {
        RuleFor(x => x.IdService).NotEmpty().NotNull();
        RuleFor(x => x.IdController).NotEmpty().NotNull();
        RuleFor(x => x.IdAction).NotEmpty().NotNull();
        RuleFor(x => x.Name).NotEmpty().NotNull().MaximumLength(FieldLength.Name);
        RuleFor(x => x.Description).NotEmpty().NotNull().MaximumLength(FieldLength.Description);
    }
}
