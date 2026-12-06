namespace CodeDesignPlus.Net.Microservice.Services.Application.Service.DataTransferObjects;

/// <summary>
/// A microservice of the platform, with its controllers and their actions.
/// </summary>
public class ServiceDto : IDtoBase
{
    /// <summary>
    /// The identifier of the microservice.
    /// </summary>
    /// <example>3f9a1c2e-7b4d-4e8a-9c1f-2d5e6a7b8c9d</example>
    public required Guid Id { get; set; }

    /// <summary>
    /// The name of the microservice.
    /// </summary>
    /// <example>ms-parking</example>
    public required string Name { get; set; } 

    /// <summary>
    /// What the microservice does.
    /// </summary>
    /// <example>Parking spots and vehicles of the residential complexes.</example>
    public required string Description { get; set; } 

    /// <summary>
    /// The controllers of the microservice.
    /// </summary>
    public List<ControllerDto> Controllers { get; set; } = [];

    /// <summary>
    /// Whether the microservice is active.
    /// </summary>
    /// <example>true</example>
    public bool IsActive { get; set; }
}
