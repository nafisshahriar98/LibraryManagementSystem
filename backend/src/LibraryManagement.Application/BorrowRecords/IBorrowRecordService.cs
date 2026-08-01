namespace LibraryManagement.Application.BorrowRecords;

public interface IBorrowRecordService
{
    Task<List<BorrowRecordDto>> GetAllAsync(
        string? search,
        CancellationToken cancellationToken = default);

    Task<BorrowRecordDto> BorrowAsync(
        BorrowBookRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> ReturnAsync(
        Guid borrowRecordId,
        CancellationToken cancellationToken = default);
}