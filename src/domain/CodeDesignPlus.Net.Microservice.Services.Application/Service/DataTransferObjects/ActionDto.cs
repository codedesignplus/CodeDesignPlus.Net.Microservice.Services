using CodeDesignPlus.Net.Microservice.Services.Domain.Enums;

namespace CodeDesignPlus.Net.Microservice.Services.Application.Service.DataTransferObjects;

/// <summary>
/// An action of a controller: one endpoint of the microservice.
/// </summary>
public class ActionDto: IDtoBase
{
    /// <summary>
    /// The identifier of the action.
    /// </summary>
    /// <example>c1d2e3f4-a5b6-4c7d-8e9f-0a1b2c3d4e5f</example>
    public Guid Id { get; set; }

    /// <summary>
    /// The name of the action, as it is in the controller.
    /// </summary>
    /// <example>GetParkingSpots</example>
    public required string Name { get; set; } 

    /// <summary>
    /// What the action does.
    /// </summary>
    /// <example>Lists the parking spots of a residential complex.</example>
    public required string Description { get; set; } 

    /// <summary>
    /// The HTTP method of the action: 1 POST, 2 PUT, 3 DELETE, 4 PATCH, 5 GET.
    /// </summary>
    /// <example>5</example>
    public Domain.Enums.HttpMethod HttpMethod { get; set; } 
}
