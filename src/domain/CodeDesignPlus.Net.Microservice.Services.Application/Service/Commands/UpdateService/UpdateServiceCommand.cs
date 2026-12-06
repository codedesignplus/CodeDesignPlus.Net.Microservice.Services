namespace CodeDesignPlus.Net.Microservice.Services.Application.Service.Commands.UpdateService;

/// <summary>
/// Updates the name, the description and the state of a microservice.
/// </summary>
/// <param name="Id">The identifier of the microservice in the catalog. Taken from the route; the value in the body is ignored. <example>3f9a1c2e-7b4d-4e8a-9c1f-2d5e6a7b8c9d</example></param>
/// <param name="Name">The name of the microservice. <example>ms-parking</example></param>
/// <param name="Description">What the microservice does. <example>Parking spots and vehicles of the residential complexes.</example></param>
/// <param name="IsActive">Whether the microservice is active. <example>true</example></param>
[DtoGenerator]
public record UpdateServiceCommand(Guid Id, string Name, string Description, bool IsActive) : ICommand;

public class Validator : AbstractValidator<UpdateServiceCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty().NotNull();
        RuleFor(x => x.Name).NotEmpty().NotNull().MaximumLength(FieldLength.Name);
        RuleFor(x => x.Description).NotEmpty().NotNull().MaximumLength(FieldLength.Description);
    }
}
