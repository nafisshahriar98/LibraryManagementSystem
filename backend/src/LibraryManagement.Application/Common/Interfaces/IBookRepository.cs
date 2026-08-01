using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Application.Common.Interfaces;

public interface IBookRepository
{
    Task<List<Book>> GetAllAsync(
        string? search,
        Guid? branchId,
        CancellationToken cancellationToken = default);

    Task<Book?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> IsbnExistsAsync(
        string isbn,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Book book,
        CancellationToken cancellationToken = default);

    void Remove(Book book);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}