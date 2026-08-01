namespace LibraryManagement.Application.Members;

public interface IMemberService
{
    Task<List<MemberDto>> GetAllAsync(
        string? search,
        CancellationToken cancellationToken = default);

    Task<MemberDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<MemberDto> CreateAsync(
        CreateMemberRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(
        Guid id,
        UpdateMemberRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> SetActiveStatusAsync(
        Guid id,
        bool isActive,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}