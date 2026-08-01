using LibraryManagement.Application.BorrowRecords;
using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Application.Common.Interfaces;

public interface IBorrowRecordRepository
{
    Task<List<BorrowRecordDto>> GetAllAsync(
        string? search,
        CancellationToken cancellationToken = default);

    Task<BorrowRecord?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> HasActiveBorrowingAsync(
        Guid memberId,
        Guid bookId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        BorrowRecord borrowRecord,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
