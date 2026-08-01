using LibraryManagement.Application.Common.Interfaces;
using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Application.Books;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IBranchRepository _branchRepository;

    public BookService(
        IBookRepository bookRepository,
        IBranchRepository branchRepository)
    {
        _bookRepository = bookRepository;
        _branchRepository = branchRepository;
    }

    public async Task<List<BookDto>> GetAllAsync(
        string? search,
        Guid? branchId,
        CancellationToken cancellationToken = default)
    {
        List<Book> books = await _bookRepository.GetAllAsync(
            search,
            branchId,
            cancellationToken);

        return books
            .Select(MapToDto)
            .ToList();
    }

    public async Task<BookDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        Book? book =
            await _bookRepository.GetByIdAsync(id, cancellationToken);

        return book is null
            ? null
            : MapToDto(book);
    }

    public async Task<BookDto> CreateAsync(
        CreateBookRequest request,
        CancellationToken cancellationToken = default)
    {
        bool isbnExists = await _bookRepository.IsbnExistsAsync(
            request.Isbn,
            cancellationToken);

        if (isbnExists)
        {
            throw new InvalidOperationException(
                "A book with this ISBN already exists.");
        }

        Branch? branch = await _branchRepository.GetByIdAsync(
            request.BranchId,
            cancellationToken);

        if (branch is null)
        {
            throw new InvalidOperationException(
                "The selected branch does not exist.");
        }

        var book = new Book(
            request.Title,
            request.Author,
            request.Isbn,
            request.Category,
            request.BranchId,
            request.TotalCopies);

        await _bookRepository.AddAsync(book, cancellationToken);
        await _bookRepository.SaveChangesAsync(cancellationToken);

        return MapToDto(book);
    }

    public async Task<bool> UpdateAsync(
        Guid id,
        UpdateBookRequest request,
        CancellationToken cancellationToken = default)
    {
        Book? book =
            await _bookRepository.GetByIdAsync(id, cancellationToken);

        if (book is null)
        {
            return false;
        }

        book.Update(
            request.Title,
            request.Author,
            request.Category,
            request.TotalCopies);

        await _bookRepository.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        Book? book =
            await _bookRepository.GetByIdAsync(id, cancellationToken);

        if (book is null)
        {
            return false;
        }

        _bookRepository.Remove(book);
        await _bookRepository.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static BookDto MapToDto(Book book)
    {
        return new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Isbn = book.Isbn,
            Category = book.Category,
            BranchId = book.BranchId,
            TotalCopies = book.TotalCopies,
            AvailableCopies = book.AvailableCopies,
            CreatedAtUtc = book.CreatedAtUtc
        };
    }
}