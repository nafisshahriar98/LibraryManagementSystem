using LibraryManagement.Application.Common.Interfaces;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    private readonly LibraryDbContext _dbContext;

    public BookRepository(LibraryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Book>> GetAllAsync(
        string? search,
        Guid? branchId,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Book> query = _dbContext.Books
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            string pattern = $"%{search.Trim()}%";

            query = query.Where(book =>
                EF.Functions.ILike(book.Title, pattern) ||
                EF.Functions.ILike(book.Author, pattern) ||
                EF.Functions.ILike(book.Isbn, pattern));
        }

        if (branchId.HasValue)
        {
            query = query.Where(
                book => book.BranchId == branchId.Value);
        }

        return await query
            .OrderBy(book => book.Title)
            .ToListAsync(cancellationToken);
    }

    public async Task<Book?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Books
            .FirstOrDefaultAsync(
                book => book.Id == id,
                cancellationToken);
    }

    public async Task<bool> IsbnExistsAsync(
        string isbn,
        CancellationToken cancellationToken = default)
    {
        string normalizedIsbn = isbn.Trim();

        return await _dbContext.Books.AnyAsync(
            book => book.Isbn == normalizedIsbn,
            cancellationToken);
    }

    public async Task AddAsync(
        Book book,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.Books.AddAsync(
            book,
            cancellationToken);
    }

    public void Remove(Book book)
    {
        _dbContext.Books.Remove(book);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}