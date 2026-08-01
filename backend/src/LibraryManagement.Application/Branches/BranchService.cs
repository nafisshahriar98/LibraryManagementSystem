using LibraryManagement.Application.Common.Interfaces;
using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Application.Branches;

public class BranchService : IBranchService
{
    private readonly IBranchRepository _branchRepository;

    public BranchService(IBranchRepository branchRepository)
    {
        _branchRepository = branchRepository;
    }

    public async Task<List<BranchDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        List<Branch> branches =
            await _branchRepository.GetAllAsync(cancellationToken);

        return branches
            .Select(MapToDto)
            .ToList();
    }

    public async Task<BranchDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        Branch? branch =
            await _branchRepository.GetByIdAsync(id, cancellationToken);

        return branch is null
            ? null
            : MapToDto(branch);
    }

    public async Task<BranchDto> CreateAsync(
        CreateBranchRequest request,
        CancellationToken cancellationToken = default)
    {
        bool codeExists = await _branchRepository.CodeExistsAsync(
            request.Code,
            cancellationToken);

        if (codeExists)
        {
            throw new InvalidOperationException(
                "A branch with this code already exists.");
        }

        var branch = new Branch(
            request.Name,
            request.Code,
            request.Address,
            request.Phone);

        await _branchRepository.AddAsync(branch, cancellationToken);
        await _branchRepository.SaveChangesAsync(cancellationToken);

        return MapToDto(branch);
    }

    public async Task<bool> UpdateAsync(
        Guid id,
        UpdateBranchRequest request,
        CancellationToken cancellationToken = default)
    {
        Branch? branch =
            await _branchRepository.GetByIdAsync(id, cancellationToken);

        if (branch is null)
        {
            return false;
        }

        branch.Update(
            request.Name,
            request.Address,
            request.Phone);

        await _branchRepository.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        Branch? branch =
            await _branchRepository.GetByIdAsync(id, cancellationToken);

        if (branch is null)
        {
            return false;
        }

        _branchRepository.Remove(branch);
        await _branchRepository.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static BranchDto MapToDto(Branch branch)
    {
        return new BranchDto
        {
            Id = branch.Id,
            Name = branch.Name,
            Code = branch.Code,
            Address = branch.Address,
            Phone = branch.Phone,
            IsActive = branch.IsActive,
            CreatedAtUtc = branch.CreatedAtUtc
        };
    }
}