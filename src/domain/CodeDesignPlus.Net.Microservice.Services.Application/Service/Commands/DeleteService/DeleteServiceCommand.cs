namespace CodeDesignPlus.Net.Microservice.Services.Application.Service.Commands.DeleteService;

/// <summary>
/// Deletes a microservice from the catalog.
/// </summary>
/// <param name="Id">The identifier of the microservice. <example>3f9a1c2e-7b4d-4e8a-9c1f-2d5e6a7b8c9d</example></param>
[DtoGenerator]
public record DeleteServiceCommand(Guid Id) : ICommand;

public class Validator : AbstractValidator<DeleteServiceCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty().NotNull();
    }
}
