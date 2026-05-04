using Library.DTO.Books;
using Library.Services.Interfaces.Repositories;

namespace Library.Services;

public sealed class BookService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBookRepository _bookRepository;

    public BookService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _bookRepository = _unitOfWork.BookRepository;
    }

    public int AddBook(BookDto book)
    {
        if (string.IsNullOrWhiteSpace(book.Title)) throw new ArgumentException("Title is required");

        if (book.PublishedYear > DateTime.UtcNow.Year) throw new ArgumentException("Invalid published year");

        return _bookRepository.Insert(book);
    }

    public void UpdateCondition(int bookId, byte condition)
    {
        var book = _unitOfWork.BookRepository.GetById(bookId) ?? throw new InvalidOperationException("Book not found");

        book.Condition = condition;
        _bookRepository.Update(book);
    }

    public void DeleteBook(int bookId)
    {
        var book = _bookRepository.GetById(bookId)?? throw new InvalidOperationException("Book not found");

        _bookRepository.Delete(bookId);
    }
}