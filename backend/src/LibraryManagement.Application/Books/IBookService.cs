namespace LibraryManagement.Application.Books;

public interface IBookService
{
    Task<List<BookDto>> GetAllAsync(
        string? search,
        Guid? branchId,
        CancellationToken cancellationToken = default);

    Task<BookDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<BookDto> CreateAsync(
        CreateBookRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(
        Guid id,
        UpdateBookRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}