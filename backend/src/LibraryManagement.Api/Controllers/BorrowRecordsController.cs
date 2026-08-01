using LibraryManagement.Application.BorrowRecords;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.Controllers;

[ApiController]
[Route("api/borrow-records")]
[Authorize(Policy = "LibraryStaff")]
public class BorrowRecordsController : ControllerBase
{
    private readonly IBorrowRecordService _borrowRecordService;

    public BorrowRecordsController(
        IBorrowRecordService borrowRecordService)
    {
        _borrowRecordService = borrowRecordService;
    }

    [HttpGet]
    public async Task<ActionResult<List<BorrowRecordDto>>> GetAll(
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        List<BorrowRecordDto> records =
            await _borrowRecordService.GetAllAsync(
                search,
                cancellationToken);

        return Ok(records);
    }

    [HttpPost]
    public async Task<ActionResult<BorrowRecordDto>> Borrow(
        BorrowBookRequest request,
        CancellationToken cancellationToken)
    {
        BorrowRecordDto record =
            await _borrowRecordService.BorrowAsync(
                request,
                cancellationToken);

        return CreatedAtAction(
            nameof(GetAll),
            new { id = record.Id },
            record);
    }

    [HttpPatch("{id:guid}/return")]
    public async Task<IActionResult> Return(
        Guid id,
        CancellationToken cancellationToken)
    {
        bool returned =
            await _borrowRecordService.ReturnAsync(
                id,
                cancellationToken);

        if (!returned)
        {
            return NotFound();
        }

        return NoContent();
    }
}
