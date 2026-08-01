using LibraryManagement.Application.Reservations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "LibraryStaff")]
public class ReservationsController : ControllerBase
{
    private readonly IReservationService _reservationService;

    public ReservationsController(
        IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ReservationDto>>> GetAll(
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        List<ReservationDto> reservations =
            await _reservationService.GetAllAsync(
                search,
                cancellationToken);

        return Ok(reservations);
    }

    [HttpPost]
    public async Task<ActionResult<ReservationDto>> Create(
        CreateReservationRequest request,
        CancellationToken cancellationToken)
    {
        ReservationDto reservation =
            await _reservationService.CreateAsync(
                request,
                cancellationToken);

        return Created(
            $"/api/reservations/{reservation.Id}",
            reservation);
    }

    [HttpPatch("{id:guid}/ready")]
    public async Task<IActionResult> MarkReady(
        Guid id,
        CancellationToken cancellationToken)
    {
        bool updated =
            await _reservationService.MarkReadyAsync(
                id,
                cancellationToken);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPatch("{id:guid}/fulfill")]
    public async Task<IActionResult> Fulfill(
        Guid id,
        CancellationToken cancellationToken)
    {
        bool updated =
            await _reservationService.FulfillAsync(
                id,
                cancellationToken);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPatch("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(
        Guid id,
        CancellationToken cancellationToken)
    {
        bool updated =
            await _reservationService.CancelAsync(
                id,
                cancellationToken);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }
}
