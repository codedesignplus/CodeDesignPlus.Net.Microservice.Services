using System.ComponentModel;
using CodeDesignPlus.Net.Core.Abstractions.Models.Pager;
using CodeDesignPlus.Net.Microservice.Services.Application.Service.DataTransferObjects;

namespace CodeDesignPlus.Net.Microservice.Services.Rest.Controllers;

/// <summary>
/// Services: the catalog of the microservices of the platform, with their controllers and actions. Each microservice
/// registers its endpoints here when it starts, and modules and roles take the endpoints they grant from this catalog.
/// </summary>
/// <param name="mediator">Mediator instance for sending commands and queries.</param>
/// <param name="mapper">Mapper instance for mapping between DTOs and commands/queries.</param>
[Route("api/[controller]")]
[ApiController]
[Description("Microservicios y sus recursos")]
public class ServiceController(IMediator mediator, IMapper mapper) : ControllerBase
{
    /// <summary>
    /// Lists the microservices
    /// </summary>
    /// <remarks>
    /// Filter, sort and page with the query parameters. For example, the active microservices by name:
    /// <c>filters=isActive=true&amp;orderBy=name</c>.
    /// </remarks>
    /// <param name="criteria">Filters, order and paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of microservices.</returns>
    [HttpGet]
    [Description("Consultar los microservicios")]
    [ProducesResponseType<Pagination<ServiceDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetServices([FromQuery] C.Criteria criteria, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAllServiceQuery(criteria), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Gets a microservice
    /// </summary>
    /// <remarks>
    /// The microservice comes with its controllers and their actions.
    /// </remarks>
    /// <param name="id">The identifier of the microservice.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The microservice.</returns>
    [HttpGet("{id}")]
    [Description("Consultar un microservicio por id")]
    [ProducesResponseType<ServiceDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetServiceById(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetServiceByIdQuery(id), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Creates a microservice
    /// </summary>
    /// <remarks>
    /// The client generates the identifier, so the request can be sent again safely after a network failure: a
    /// second request with the same identifier changes nothing.
    /// </remarks>
    /// <param name="data">The microservice.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The microservice was created.</returns>
    [HttpPost]
    [Description("Crear un microservicio")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CreateService([FromBody] CreateServiceDto data, CancellationToken cancellationToken)
    {
        await mediator.Send(mapper.Map<CreateServiceCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Adds a controller to a microservice
    /// </summary>
    /// <remarks>
    /// If the microservice already has a controller with the same name, it is kept as it is.
    /// </remarks>
    /// <param name="id">The identifier of the microservice.</param>
    /// <param name="data">The controller.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The controller was added.</returns>
    [HttpPost("{id}/controller")]
    [Description("Agregar un controlador a un microservicio")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> AddController(Guid id, [FromBody] AddControllerDto data, CancellationToken cancellationToken)
    {
        data.IdService = id;

        await mediator.Send(mapper.Map<AddControllerCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Adds an action to a controller
    /// </summary>
    /// <remarks>
    /// If the controller already has an action with the same name, it is kept as it is.
    /// </remarks>
    /// <param name="id">The identifier of the microservice.</param>
    /// <param name="idController">The identifier of the controller.</param>
    /// <param name="data">The action.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The action was added.</returns>
    [HttpPost("{id}/controller/{idController}/action")]
    [Description("Agregar una acción a un controlador")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> AddAction(Guid id, Guid idController, [FromBody] AddActionDto data, CancellationToken cancellationToken)
    {
        data.IdService = id;
        data.IdController = idController;

        await mediator.Send(mapper.Map<AddActionCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Updates a microservice
    /// </summary>
    /// <remarks>
    /// Changes the name, the description and whether the microservice is active. Its controllers stay as they are.
    /// </remarks>
    /// <param name="id">The identifier of the microservice.</param>
    /// <param name="data">The new data of the microservice.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The microservice was updated.</returns>
    [HttpPut("{id}")]
    [Description("Actualizar un microservicio")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateService(Guid id, [FromBody] UpdateServiceDto data, CancellationToken cancellationToken)
    {
        data.Id = id;

        await mediator.Send(mapper.Map<UpdateServiceCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Updates a controller
    /// </summary>
    /// <remarks>
    /// Changes the name and the description of the controller. Its actions stay as they are.
    /// </remarks>
    /// <param name="id">The identifier of the microservice.</param>
    /// <param name="idController">The identifier of the controller.</param>
    /// <param name="data">The new data of the controller.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The controller was updated.</returns>
    [HttpPut("{id}/controller/{idController}")]
    [Description("Actualizar un controlador")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateController(Guid id, Guid idController, [FromBody] UpdateControllerDto data, CancellationToken cancellationToken)
    {
        data.IdService = id;
        data.IdController = idController;

        await mediator.Send(mapper.Map<UpdateControllerCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Updates an action
    /// </summary>
    /// <remarks>
    /// Changes the name, the description and the HTTP method of the action.
    /// </remarks>
    /// <param name="id">The identifier of the microservice.</param>
    /// <param name="idController">The identifier of the controller.</param>
    /// <param name="idAction">The identifier of the action.</param>
    /// <param name="data">The new data of the action.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The action was updated.</returns>
    [HttpPut("{id}/controller/{idController}/action/{idAction}")]
    [Description("Actualizar una acción")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateAction(Guid id, Guid idController, Guid idAction, [FromBody] UpdateActionDto data, CancellationToken cancellationToken)
    {
        data.IdService = id;
        data.IdController = idController;
        data.IdAction = idAction;

        await mediator.Send(mapper.Map<UpdateActionCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Deletes a microservice
    /// </summary>
    /// <param name="id">The identifier of the microservice.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The microservice was deleted.</returns>
    [HttpDelete("{id}")]
    [Description("Eliminar un microservicio")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteService(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteServiceCommand(id), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Removes a controller from a microservice
    /// </summary>
    /// <remarks>
    /// The actions of the controller are removed with it.
    /// </remarks>
    /// <param name="id">The identifier of the microservice.</param>
    /// <param name="idController">The identifier of the controller.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The controller was removed.</returns>
    [HttpDelete("{id}/controller/{idController}")]
    [Description("Quitar un controlador de un microservicio")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoveController(Guid id, Guid idController, CancellationToken cancellationToken)
    {
        await mediator.Send(new RemoveControllerCommand(id, idController), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Removes an action from a controller
    /// </summary>
    /// <param name="id">The identifier of the microservice.</param>
    /// <param name="idController">The identifier of the controller.</param>
    /// <param name="idAction">The identifier of the action.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The action was removed.</returns>
    [HttpDelete("{id}/controller/{idController}/action/{idAction}")]
    [Description("Quitar una acción de un controlador")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoveAction(Guid id, Guid idController, Guid idAction, CancellationToken cancellationToken)
    {
        await mediator.Send(new RemoveActionCommand(id, idController, idAction), cancellationToken);

        return NoContent();
    }
}