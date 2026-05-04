using Library.DTO.Books;
using Library.Repositories;
using Library.Services.Interfaces.Repositories;

namespace Library.Tests.Repositories;

[TestFixture]
internal class PublisherRepositoryTests : RepositoryTestBase
{
    private IPublisherRepository _repository = null!;

    [SetUp]
    public void TestSetup()
    {
        _repository = _unitOfWork.PublisherRepository;
    }

    [Test]
    public void Insert_ShouldInsert()
    {
        PublisherDto publisher = new()
        {
            Name = "Books in Batumi",
            Phone = "+995 599 12 34 56",
            Email = "test@publisher.com",
            AddressLine1 = "123 Batumi St",
            CityId = 1
        };

        // Act
        int newPublisherId = _repository.Insert(publisher);
        PublisherDto? insertedPublisher = _repository.GetById(newPublisherId);

        // Assert
        Assert.That(newPublisherId, Is.GreaterThan(0));
        Assert.That(newPublisherId, Is.EqualTo(insertedPublisher!.PublisherID));
        Assert.That(insertedPublisher.Name, Is.EqualTo(publisher.Name));
        Assert.That(insertedPublisher.Phone, Is.EqualTo(publisher.Phone));
        Assert.That(insertedPublisher.AddressLine1, Is.EqualTo(publisher.AddressLine1));
        Assert.That(insertedPublisher.CityId, Is.EqualTo(publisher.CityId));
        Assert.That(insertedPublisher.Email, Is.EqualTo(publisher.Email));
    }

    [Test]
    public void Insert_ShouldNotInsert()
    {
        PublisherDto publisher = new()
        {
            Name = null!,
            Email = "BooksBatumi@gmail.com"
        };

        // Act & Assert
        Assert.Throws<SqlException>(() => _repository.Insert(publisher));
    }

    [Test]
    public void Update_ShouldUpdate()
    {
        PublisherDto publisher = _repository.GetById(1)!;
        {
            publisher.Name = "UpdatedName";
            publisher.Phone = "+1-212-555-0000";
            publisher.AddressLine1 = "50 West 21st Street";
            publisher.CityId = 2;
        }

        // Act
        _repository.Update(publisher);
        PublisherDto? updatedPublisher = _repository.GetById(1);

        // Assert
        Assert.That(updatedPublisher, Is.Not.Null);
        Assert.That(updatedPublisher!.Name, Is.EqualTo(publisher.Name));
        Assert.That(updatedPublisher.Phone, Is.EqualTo(publisher.Phone));
        Assert.That(updatedPublisher.AddressLine1, Is.EqualTo(publisher.AddressLine1));
        Assert.That(updatedPublisher.CityId, Is.EqualTo(publisher.CityId));
    }

    [Test]
    public void Update_ShouldNotUpdate()
    {
        PublisherDto publisher = _repository.GetById(1)!;
        publisher.Name = null!;

        // Act & Assert
        Assert.Throws<SqlException>(() => _repository.Update(publisher));
    }

    [Test]
    public void Delete_ShouldDelete()
    {
        // Act
        _repository.Delete(2);
        PublisherDto? deletedPublisher = _repository.GetById(2);

        // Assert
        Assert.That(deletedPublisher, Is.Null);
    }

    [Test]
    public void Delete_ShouldNotDelete_NonExistentId()
    {
        // Act & Assert
        Assert.DoesNotThrow(() => _repository.Delete(999));
    }

    [Test]
    public void GetById_ShouldReturnAuthor_WhenFound()
    {
        // Act
        PublisherDto? publisher = _repository.GetById(3);

        // Assert
        Assert.That(publisher, Is.Not.Null);
        Assert.That(publisher!.PublisherID, Is.EqualTo(3));
    }

    [Test]
    public void GetById_ShouldReturnNull_WhenNotFound()
    {
        // Act
        PublisherDto? publisher = _repository.GetById(999);

        // Assert
        Assert.That(publisher, Is.Null);
    }

    [Test]
    public void Search_ShouldReturnResults()
    {
        // Act
        IEnumerable<PublisherDto> publishers = _repository.Search("e");

        // Assert
        Assert.That(publishers, Is.Not.Empty);
        Assert.That(publishers.Any(p => p.Name.Contains("Sunrise Publishing")));
    }

    [Test]
    public void Search_ShouldReturnEmpty_WhenNoResults()
    {
        // Act
        IEnumerable<PublisherDto> results = _repository.Search("NonExistentPublisherName");
        // Assert
        Assert.That(results, Is.Empty);
    }
}