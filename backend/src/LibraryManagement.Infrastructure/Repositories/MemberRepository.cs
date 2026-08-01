using LibraryManagement.Application.Common.Interfaces;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Infrastructure.Repositories;

public class MemberRepository : IMemberRepository
{
    private readonly LibraryDbContext _dbContext;

    public MemberRepository(LibraryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Member>> GetAllAsync(
        string? search,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Member> query = _dbContext.Members
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            string pattern = $"%{search.Trim()}%";

            query = query.Where(member =>
                EF.Functions.ILike(member.FullName, pattern) ||
                EF.Functions.ILike(member.MemberNumber, pattern) ||
                EF.Functions.ILike(member.Email, pattern) ||
                EF.Functions.ILike(member.Phone, pattern));
        }

        return await query
            .OrderBy(member => member.FullName)
            .ToListAsync(cancellationToken);
    }

    public async Task<Member?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Members
            .FirstOrDefaultAsync(
                member => member.Id == id,
                cancellationToken);
    }

    public async Task<bool> MemberNumberExistsAsync(
        string memberNumber,
        CancellationToken cancellationToken = default)
    {
        string normalizedNumber =
            memberNumber.Trim().ToUpperInvariant();

        return await _dbContext.Members.AnyAsync(
            member => member.MemberNumber == normalizedNumber,
            cancellationToken);
    }

    public async Task<bool> EmailExistsAsync(
        string email,
        Guid? excludedMemberId,
        CancellationToken cancellationToken = default)
    {
        string normalizedEmail =
            email.Trim().ToLowerInvariant();

        return await _dbContext.Members.AnyAsync(
            member =>
                member.Email == normalizedEmail &&
                (!excludedMemberId.HasValue ||
                 member.Id != excludedMemberId.Value),
            cancellationToken);
    }

    public async Task AddAsync(
        Member member,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.Members.AddAsync(
            member,
            cancellationToken);
    }

    public void Remove(Member member)
    {
        _dbContext.Members.Remove(member);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}