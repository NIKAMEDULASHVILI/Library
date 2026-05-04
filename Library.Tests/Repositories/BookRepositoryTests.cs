using Library.DTO.Books;
using Library.Repositories;
using Library.Services.Interfaces.Repositories;

namespace Library.Tests.Repositories;

[TestFixture]
internal class BookRepositoryTests : RepositoryTestBase
{
    private IBookRepository _repository = null!;

    [SetUp]
    public void TestSetup()
    {
        _repository = _unitOfWork.BookRepository;
    }

    [Test]
    public void Insert_ShouldInsert()
    {
        BookDto book = new()
        {
            //removed publishedYear field and added ISBN instead
            Title = "To Kill a Mockingbird",
            ISBN = "1482349589",
            Condition = 5,
            PublisherID = 1,
            Annotation = "A novel about the serious issues"
        };

        // Act
        int newBookId = _repository.Insert(book);
        BookDto? insertedBook = _repository.GetById(newBookId);

        // Assert
        Assert.That(newBookId, Is.GreaterThan(0));
        Assert.That(newBookId, Is.EqualTo(insertedBook!.BookID));
        Assert.That(insertedBook.Title, Is.EqualTo(book.Title));
        Assert.That(insertedBook.ISBN, Is.EqualTo(book.ISBN));
        Assert.That(insertedBook.Condition, Is.EqualTo(book.Condition));
        Assert.That(insertedBook.PublisherID, Is.EqualTo(book.PublisherID));
        Assert.That(insertedBook.Annotation, Is.EqualTo(book.Annotation));
    }

    [Test]
    public void Insert_ShouldNotInsert()
    {
        BookDto book = new()
        {
            Title = null!,
            PublishedYear = 1960
        };

        // Act & Assert
        Assert.Throws<SqlException>(() => _repository.Insert(book));
    }

    [Test]
    public void Update_ShouldUpdate()
    {
        BookDto book = _repository.GetById(1)!;
        book.Title = "1984";
        book.PublishedYear = 1949;
        book.Comment = "Updated Comment";

        // Act
        _repository.Update(book);
        BookDto? updatedBook = _repository.GetById(1);

        // Assert

        //added assert for comment
        Assert.That(updatedBook, Is.Not.Null);
        Assert.That(updatedBook!.Title, Is.EqualTo(book.Title));
        Assert.That(updatedBook.PublishedYear, Is.EqualTo(book.PublishedYear));
        Assert.That(updatedBook.Comment, Is.EqualTo(book.Comment));
    }

    [Test]
    public void Update_ShouldNotUpdate()
    {
        BookDto book = _repository.GetById(1)!;
        book.Title = null!;

        // Act & Assert
        Assert.Throws<SqlException>(() => _repository.Update(book));
    }

    [Test]
    public void Delete_ShouldDelete()
    {
        // Act
        _repository.Delete(2);
        BookDto? deletedBook = _repository.GetById(2);

        // Assert
        Assert.That(deletedBook, Is.Null);
    }

    [Test]
    public void Delete_ShouldNotDelete_NonExistentId()
    {
        // Act & Assert
        Assert.DoesNotThrow(() => _repository.Delete(9999));
    }

    [Test]
    public void GetById_ShouldReturnBook_WhenFound()
    {
        // Act
        BookDto? book = _repository.GetById(3);

        // Assert
        Assert.That(book, Is.Not.Null);
        Assert.That(book!.Title, Is.EqualTo("Mystery of the Old Mansion"));
    }

    [Test]
    public void GetById_ShouldReturnNull_WhenNotFound()
    {
        // Act
        BookDto? book = _repository.GetById(9999);

        // Assert
        Assert.That(book, Is.Null);
    }

    [Test]
    public void Search_ShouldReturnResults()
    {
        // Act
        IEnumerable<BookDto> books = _repository.Search("t");

        // Assert

        //added assert for extra book in books list
        Assert.That(books, Is.Not.Empty);
        Assert.That(books.Any(b => b.Title.Contains("Mystery of the Old Mansion")));
    }

    [Test]
    public void Search_ShouldReturnEmpty_WhenNoResults()
    {
        // Act
        IEnumerable<BookDto> books = _repository.Search("NonExistentTitle");

        // Assert
        Assert.That(books, Is.Empty);
    }
}
