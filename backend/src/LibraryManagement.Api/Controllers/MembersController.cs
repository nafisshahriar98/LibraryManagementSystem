using LibraryManagement.Application.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "LibraryStaff")]
public class MembersController : ControllerBase
{
    private readonly IMemberService _memberService;

    public MembersController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    [HttpGet]
    public async Task<ActionResult<List<MemberDto>>> GetAll(
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        List<MemberDto> members =
            await _memberService.GetAllAsync(
                search,
                cancellationToken);

        return Ok(members);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MemberDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        MemberDto? member =
            await _memberService.GetByIdAsync(
                id,
                cancellationToken);

        if (member is null)
        {
            return NotFound();
        }

        return Ok(member);
    }

    [HttpPost]
    public async Task<ActionResult<MemberDto>> Create(
        CreateMemberRequest request,
        CancellationToken cancellationToken)
    {
        MemberDto member =
            await _memberService.CreateAsync(
                request,
                cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = member.Id },
            member);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateMemberRequest request,
        CancellationToken cancellationToken)
    {
        bool updated = await _memberService.UpdateAsync(
            id,
            request,
            cancellationToken);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(
        Guid id,
        UpdateMemberStatusRequest request,
        CancellationToken cancellationToken)
    {
        bool updated =
            await _memberService.SetActiveStatusAsync(
                id,
                request.IsActive,
                cancellationToken);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        bool deleted =
            await _memberService.DeleteAsync(
                id,
                cancellationToken);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
