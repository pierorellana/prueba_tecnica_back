using BancoGuayaquil.Movements.Application.DTOs;
using BancoGuayaquil.Movements.Application.Exceptions;
using BancoGuayaquil.Movements.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BancoGuayaquil.Movements.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class MovementsController(IMovementService movementService) : ControllerBase
{
    /// <summary>
    /// Gets account movements with pagination, text search and date filters.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponseDto<PaginatedResponseDto<MovementDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponseDto<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponseDto<PaginatedResponseDto<MovementDto>>>> GetMovements(
        [FromQuery] MovementQueryRequestDto request,
        CancellationToken cancellationToken)
    {
        var movements = await movementService.GetMovementsAsync(request, cancellationToken);
        return Ok(ApiResponseDto<PaginatedResponseDto<MovementDto>>.Success(movements));
    }

    /// <summary>
    /// Gets the detail of a movement by id.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponseDto<MovementDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponseDto<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponseDto<MovementDetailDto>>> GetMovement(
        Guid id,
        CancellationToken cancellationToken)
    {
        try
        {
            var movement = await movementService.GetMovementByIdAsync(id, cancellationToken);
            return Ok(ApiResponseDto<MovementDetailDto>.Success(movement));
        }
        catch (NotFoundException exception)
        {
            return NotFound(ApiResponseDto<object>.Failure(exception.Message));
        }
    }
}
