using Library.DTO.Books;
using Library.Services;
using Library.Services.Interfaces.Repositories;
using Moq;

namespace Library.Tests.Services;

[TestFixture]
public class BookServiceTests
{
    private Mock<IUnitOfWork> _unitOfWorkMock;
    private Mock<IBookRepository> _bookRepositoryMock;
    private BookService _bookService;

    [SetUp]
    public void Setup()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _bookRepositoryMock = new Mock<IBookRepository>();

        _unitOfWorkMock
            .Setup(uow => uow.BookRepository)
            .Returns(_bookRepositoryMock.Object);

        _bookService = new BookService(_unitOfWorkMock.Object);
    }

    [Test]
    public void AddBook_ValidBook_ReturnsInsertedBookId()
    {
        var bookDto = new BookDto
        {
            Title = "Clean Code",
            ISBN = "9780132350884",
            PublishedYear = 2008
        };

        _bookRepositoryMock
            .Setup(bookRepository => bookRepository.Insert(bookDto))
            .Returns(1);

        var returnedBookId = _bookService.AddBook(bookDto);

        Assert.That(returnedBookId, Is.EqualTo(1));

        _bookRepositoryMock.Verify(
            bookRepository => bookRepository.Insert(bookDto),
            Times.Once);
    }

    [Test]
    public void AddBook_EmptyTitle_ThrowsArgumentException()
    {
        var bookDto = new BookDto
        {
            Title = "",
            ISBN = "123",
            PublishedYear = 2000
        };

        Assert.Throws<ArgumentException>(() =>
            _bookService.AddBook(bookDto));

        _bookRepositoryMock.Verify(
            bookRepository => bookRepository.Insert(It.IsAny<BookDto>()),
            Times.Never);
    }

    [Test]
    public void UpdateCondition_BookExists_UpdatesCondition()
    {
        var existingBook = new BookDto
        {
            BookID = 1,
            Condition = 2
        };

        _bookRepositoryMock
            .Setup(bookRepository => bookRepository.GetById(1))
            .Returns(existingBook);

        _bookService.UpdateCondition(1, 5);

        Assert.That(existingBook.Condition, Is.EqualTo(5));

        _bookRepositoryMock.Verify(
            bookRepository => bookRepository.Update(existingBook),
            Times.Once);
    }

    [Test]
    public void UpdateCondition_BookDoesNotExist_ThrowsException()
    {
        _bookRepositoryMock
            .Setup(bookRepository => bookRepository.GetById(1))
            .Returns((BookDto?)null);

        Assert.Throws<InvalidOperationException>(() =>
            _bookService.UpdateCondition(1, 3));

        _bookRepositoryMock.Verify(
            bookRepository => bookRepository.Update(It.IsAny<BookDto>()),
            Times.Never);
    }

    [Test]
    public void DeleteBook_BookExists_DeletesBook()
    {
        var existingBook = new BookDto
        {
            BookID = 1
        };

        _bookRepositoryMock
            .Setup(bookRepository => bookRepository.GetById(1))
            .Returns(existingBook);

        _bookService.DeleteBook(1);

        _bookRepositoryMock.Verify(
            bookRepository => bookRepository.Delete(1),
            Times.Once);
    }

    [Test]
    public void DeleteBook_BookDoesNotExist_ThrowsException()
    {
        _bookRepositoryMock
            .Setup(bookRepository => bookRepository.GetById(1))
            .Returns((BookDto?)null);

        Assert.Throws<InvalidOperationException>(() =>
            _bookService.DeleteBook(1));

        _bookRepositoryMock.Verify(
            bookRepository => bookRepository.Delete(It.IsAny<int>()),
            Times.Never);
    }
}
