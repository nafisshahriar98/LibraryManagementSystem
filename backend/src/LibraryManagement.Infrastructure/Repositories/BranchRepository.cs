using LibraryManagement.Application.Common.Interfaces;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Infrastructure.Repositories;

public class BranchRepository : IBranchRepository
{
    private readonly LibraryDbContext _dbContext;

    public BranchRepository(LibraryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Branch>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Branches
            .AsNoTracking()
            .OrderBy(branch => branch.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Branch?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Branches
            .FirstOrDefaultAsync(
                branch => branch.Id == id,
                cancellationToken);
    }

    public async Task<bool> CodeExistsAsync(
        string code,
        CancellationToken cancellationToken = default)
    {
        string normalizedCode = code.Trim().ToUpperInvariant();

        return await _dbContext.Branches.AnyAsync(
            branch => branch.Code == normalizedCode,
            cancellationToken);
    }

    public async Task AddAsync(
        Branch branch,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.Branches.AddAsync(
            branch,
            cancellationToken);
    }

    public void Remove(Branch branch)
    {
        _dbContext.Branches.Remove(branch);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}