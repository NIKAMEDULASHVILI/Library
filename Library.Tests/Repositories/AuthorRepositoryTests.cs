using Library.DTO.People;
using Library.Services.Interfaces.Repositories;

namespace Library.Tests.Repositories;

[TestFixture]
internal class AuthorRepositoryTests : RepositoryTestBase
{
    private IAuthorRepository _repository = null!;

    [SetUp]
    public void TestSetup()
    {
        _repository = _unitOfWork.AuthorRepository;
    }

    [Test]
    public void Insert_ShouldInsert()
    {
        AuthorDto author = new()
        {
            FirstName = "Jon",
            LastName = "Doel",
            Gender = 'M',
            BirthDate = new DateTime(1903, 6, 25),
            NationalityID = 1,
            CityID = 1
        };

        // Act
        _unitOfWork.OpenConnection();
        int newAuthorId = _repository.Insert(author);
        AuthorDto? insertedAuthor = _repository.GetById(newAuthorId);
        _unitOfWork.CloseConnection();

        // Assert
        Assert.That(newAuthorId, Is.GreaterThan(0));
        Assert.That(newAuthorId, Is.EqualTo(insertedAuthor!.AuthorID));
        Assert.That(insertedAuthor!.FirstName, Is.EqualTo(author.FirstName));
        Assert.That(insertedAuthor!.BirthDate, Is.EqualTo(author.BirthDate));
        Assert.That(insertedAuthor.NationalityID, Is.EqualTo(author.NationalityID));
        Assert.That(insertedAuthor.CityID, Is.EqualTo(author.CityID));
    }

    [Test]
    public void Insert_ShouldNotInsert()
    {
        AuthorDto author = new()
        {
            FirstName = null!,
            Gender = 'M',
        };
        // Act & Assert
        _unitOfWork.OpenConnection();
        Assert.Throws<SqlException>(() => _repository.Insert(author));
        _unitOfWork.CloseConnection();
    }

    [Test]
    public void Update_ShouldUpdate()
    {
        _unitOfWork.OpenConnection();
        AuthorDto author = _repository.GetById(1)!;
        author.FirstName = "UpdatedFirstName";
        author.BirthDate = DateTime.Now;
        author.NationalityID = 2; author.CityID = 3;

        // Act
        _repository.Update(author);
        AuthorDto? updatedAuthor = _repository.GetById(1);
        _unitOfWork.CloseConnection();

        // Assert
        Assert.That(updatedAuthor, Is.Not.Null);
        Assert.That(updatedAuthor!.FirstName, Is.EqualTo(author.FirstName));
        Assert.That(updatedAuthor!.BirthDate?.Date,Is.EqualTo(author.BirthDate!.Value.Date));
        Assert.That(updatedAuthor!.NationalityID, Is.EqualTo(author.NationalityID));
    }

    [Test]
    public void Update_ShouldNotUpdate()
    {
        _unitOfWork.OpenConnection();
        AuthorDto author = _repository.GetById(1)!;
        author.FirstName = null!;

        // Act & Assert
        Assert.Throws<SqlException>(() => _repository.Update(author));
        _unitOfWork.CloseConnection();
    }

    [Test]
    public void Delete_ShouldDelete()
    {
        // Act
        _unitOfWork.OpenConnection();
        _repository.Delete(2);
        AuthorDto? deletedAuthor = _repository.GetById(2);
        _unitOfWork.CloseConnection();

        // Assert
        Assert.That(deletedAuthor, Is.Null);
    }

    [Test]
    public void GetById_ShouldReturnAuthor_WhenFound()
    {
        // Act
        _unitOfWork.OpenConnection();
        AuthorDto? author = _repository.GetById(3);
        _unitOfWork.CloseConnection();

        // Assert
        Assert.That(author, Is.Not.Null);
        Assert.That(author!.AuthorID, Is.EqualTo(3));
    }

    [Test]
    public void GetById_ShouldReturnNull_WhenNotFound()
    {
        // Act
        _unitOfWork.OpenConnection();
        AuthorDto? author = _repository.GetById(999);
        _unitOfWork.CloseConnection();

        // Assert
        Assert.That(author, Is.Null);

    }

    [Test]
    public void Search_ShouldReturnResults()
    {
        // Act
        _unitOfWork.OpenConnection();
        IEnumerable<AuthorDto> authors = _repository.Search("j");
        _unitOfWork.CloseConnection();

        // Assert
        Assert.That(authors, Is.Not.Empty);
        Assert.That(authors.Any(a => a.LastName!.Contains("Johnson")));
    }

    [Test]
    public void Search_ShouldReturnEmpty_WhenNoResult()
    {
        // Act
        _unitOfWork.OpenConnection();
        IEnumerable<AuthorDto> results = _repository.Search("NO_AUTHOR_LIKE_THIS");
        _unitOfWork.CloseConnection();

        // Assert
        Assert.That(results, Is.Empty);
    }


    [Test]
    public void Transaction_ShouldCommit()
    {
        // Arrange
        List<AuthorDto> authorsToInsert = new()
        {
            new AuthorDto { FirstName = "TestAuthor1", Biography = "Description1" },
            new AuthorDto { FirstName = "TestAuthor2", Biography = "Description2" },
            new AuthorDto { FirstName = "TestAuthor3", Biography = "Description3" }
        };
        SortedSet<int> insertedIds = new();
        SortedSet<int> loadedIds = new();

        // Act
        _unitOfWork.OpenConnection();
        _unitOfWork.BeginTransaction();
        foreach (var author in authorsToInsert)
        {
            int id = _repository.Insert(author);
            insertedIds.Add(id);
        }
        _unitOfWork.CommitTransaction();

        foreach (var id in insertedIds)
        {
            AuthorDto? loadedAuthor = _repository.GetById(id);
            if (loadedAuthor != null)
                loadedIds.Add(loadedAuthor.AuthorID);
        }
        _unitOfWork.CloseConnection();

        // Assert
        Assert.That(insertedIds.Count, Is.EqualTo(authorsToInsert.Count));
        Assert.That(loadedIds.Count, Is.EqualTo(authorsToInsert.Count));
        Assert.That(loadedIds.SetEquals(insertedIds), Is.True);
    }

    [Test]
    public void Transaction_ShouldRollback()
    {
        // Arrange
        List<AuthorDto> authorsToInsert = new()
        {
            new AuthorDto { FirstName = "TestAuthor1", Biography = "Description1" },
            new AuthorDto { FirstName = "TestAuthor2", Biography = "Description2" },
            new AuthorDto { FirstName = "TestAuthor3", Biography = "Description3" }
        };
        SortedSet<int> insertedIds = new();
        SortedSet<int> loadedIds = new();

        // Act
        _unitOfWork.OpenConnection();
        _unitOfWork.BeginTransaction();
        foreach (var author in authorsToInsert)
        {
            int id = _repository.Insert(author);
            insertedIds.Add(id);
        }
        _unitOfWork.RollbackTransaction();

        foreach (var id in insertedIds)
        {
            AuthorDto? loadedAuthor = _repository.GetById(id);
            if (loadedAuthor != null)
                loadedIds.Add(loadedAuthor.AuthorID);
        }
        _unitOfWork.CloseConnection();

        // Assert
        Assert.That(insertedIds.Count, Is.EqualTo(authorsToInsert.Count));
        Assert.That(loadedIds.Count, Is.EqualTo(0));
        Assert.That(loadedIds.SetEquals(insertedIds), Is.False);
    }
}