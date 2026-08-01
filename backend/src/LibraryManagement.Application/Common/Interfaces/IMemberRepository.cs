using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Application.Common.Interfaces;

public interface IMemberRepository
{
    Task<List<Member>> GetAllAsync(
        string? search,
        CancellationToken cancellationToken = default);

    Task<Member?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> MemberNumberExistsAsync(
        string memberNumber,
        CancellationToken cancellationToken = default);

    Task<bool> EmailExistsAsync(
        string email,
        Guid? excludedMemberId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Member member,
        CancellationToken cancellationToken = default);

    void Remove(Member member);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}