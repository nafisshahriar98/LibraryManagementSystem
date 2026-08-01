using LibraryManagement.Application.Common.Interfaces;
using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Application.Members;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;

    public MemberService(IMemberRepository memberRepository)
    {
        _memberRepository = memberRepository;
    }

    public async Task<List<MemberDto>> GetAllAsync(
        string? search,
        CancellationToken cancellationToken = default)
    {
        List<Member> members =
            await _memberRepository.GetAllAsync(
                search,
                cancellationToken);

        return members
            .Select(MapToDto)
            .ToList();
    }

    public async Task<MemberDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        Member? member =
            await _memberRepository.GetByIdAsync(id, cancellationToken);

        return member is null
            ? null
            : MapToDto(member);
    }

    public async Task<MemberDto> CreateAsync(
        CreateMemberRequest request,
        CancellationToken cancellationToken = default)
    {
        bool numberExists =
            await _memberRepository.MemberNumberExistsAsync(
                request.MemberNumber,
                cancellationToken);

        if (numberExists)
        {
            throw new InvalidOperationException(
                "This member number is already in use.");
        }

        bool emailExists =
            await _memberRepository.EmailExistsAsync(
                request.Email,
                null,
                cancellationToken);

        if (emailExists)
        {
            throw new InvalidOperationException(
                "This email address is already in use.");
        }

        var member = new Member(
            request.MemberNumber,
            request.FullName,
            request.Email,
            request.Phone);

        await _memberRepository.AddAsync(
            member,
            cancellationToken);

        await _memberRepository.SaveChangesAsync(
            cancellationToken);

        return MapToDto(member);
    }

    public async Task<bool> UpdateAsync(
        Guid id,
        UpdateMemberRequest request,
        CancellationToken cancellationToken = default)
    {
        Member? member =
            await _memberRepository.GetByIdAsync(id, cancellationToken);

        if (member is null)
        {
            return false;
        }

        bool emailExists =
            await _memberRepository.EmailExistsAsync(
                request.Email,
                id,
                cancellationToken);

        if (emailExists)
        {
            throw new InvalidOperationException(
                "This email address is already in use.");
        }

        member.Update(
            request.FullName,
            request.Email,
            request.Phone);

        await _memberRepository.SaveChangesAsync(
            cancellationToken);

        return true;
    }

    public async Task<bool> SetActiveStatusAsync(
        Guid id,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        Member? member =
            await _memberRepository.GetByIdAsync(id, cancellationToken);

        if (member is null)
        {
            return false;
        }

        if (isActive)
        {
            member.Activate();
        }
        else
        {
            member.Deactivate();
        }

        await _memberRepository.SaveChangesAsync(
            cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        Member? member =
            await _memberRepository.GetByIdAsync(id, cancellationToken);

        if (member is null)
        {
            return false;
        }

        _memberRepository.Remove(member);

        await _memberRepository.SaveChangesAsync(
            cancellationToken);

        return true;
    }

    private static MemberDto MapToDto(Member member)
    {
        return new MemberDto
        {
            Id = member.Id,
            MemberNumber = member.MemberNumber,
            FullName = member.FullName,
            Email = member.Email,
            Phone = member.Phone,
            IsActive = member.IsActive,
            CreatedAtUtc = member.CreatedAtUtc
        };
    }
}