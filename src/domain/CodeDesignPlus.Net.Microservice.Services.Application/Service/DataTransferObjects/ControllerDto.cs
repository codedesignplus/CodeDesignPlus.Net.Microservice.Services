namespace CodeDesignPlus.Net.Microservice.Services.Application.Service.DataTransferObjects;

/// <summary>
/// A controller of a microservice, with its actions.
/// </summary>
public class ControllerDto: IDtoBase
{
    /// <summary>
    /// The identifier of the controller.
    /// </summary>
    /// <example>b7e2d4a1-9c3f-4a5b-8e6d-1f2a3b4c5d6e</example>
    public Guid Id { get; set; }

    /// <summary>
    /// The name of the controller, without the <c>Controller</c> suffix.
    /// </summary>
    /// <example>Parking</example>
    public required string Name { get; set; } 

    /// <summary>
    /// What the controller manages.
    /// </summary>
    /// <example>Parking spots of a residential complex.</example>
    public required string Description { get; set; } 

    /// <summary>
    /// The actions of the controller.
    /// </summary>
    public List<ActionDto> Actions { get; set; } = [];
}
