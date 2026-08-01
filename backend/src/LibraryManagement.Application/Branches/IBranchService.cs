namespace LibraryManagement.Application.Branches;

public interface IBranchService
{
    Task<List<BranchDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<BranchDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<BranchDto> CreateAsync(
        CreateBranchRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(
        Guid id,
        UpdateBranchRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}