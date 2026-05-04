using Library.DTO.Shared;
using Library.Repositories;
using Library.Services.Interfaces.Repositories;

namespace Library.Tests.Repositories;

[TestFixture]
internal class NationalityRepositoryTests : RepositoryTestBase
{
    private INationalityRepository _repository = null!;

    [SetUp]
    public void TestSetup()
    {
        _repository = _unitOfWork.NationalityRepository;
    }

    [Test]
    public void Insert_ShouldInsert()
    {
        NationalityDto nationality = new()
        {
            Name = "Georgian"
        };

        // Act
        int newNationalityId = _repository.Insert(nationality);
        NationalityDto? insertedNationality = _repository.GetById(newNationalityId);

        // Assert
        Assert.That(newNationalityId, Is.GreaterThan(0));
        Assert.That(newNationalityId, Is.EqualTo(insertedNationality!.NationalityID));
        Assert.That(insertedNationality, Is.Not.Null);
        Assert.That(insertedNationality!.Name, Is.EqualTo(nationality.Name));
    }

    [Test]
    public void Insert_ShouldNotInsert()
    {
        NationalityDto nationality = new()
        {
            Name = null!
        };

        // Act & Assert
        Assert.Throws<SqlException>(() => _repository.Insert(nationality));
    }

    [Test]
    public void Update_ShouldUpdate()
    {
        NationalityDto nationality = _repository.GetById(1)!;
        nationality.Name = "UpdatedName";

        // Act
        _repository.Update(nationality);
        NationalityDto? updatedNationality = _repository.GetById(1);

        // Assert
        Assert.That(updatedNationality, Is.Not.Null);
        Assert.That(updatedNationality!.Name, Is.EqualTo("UpdatedName"));
    }

    [Test]
    public void Update_ShouldNotUpdate()
    {
        NationalityDto nationality = _repository.GetById(1)!;
        nationality.Name = null!;

        // Act & Assert
        Assert.Throws<SqlException>(() => _repository.Update(nationality));
    }

    [Test]
    public void Delete_ShouldDelete()
    {
        // Act
        _repository.Delete(2);
        NationalityDto? deletedNationality = _repository.GetById(2);

        // Assert
        Assert.That(deletedNationality, Is.Null);
    }

    [Test]
    public void Delete_ShouldNotDelete_NonExistingId()
    {
        // Act & Assert
        Assert.DoesNotThrow(() => _repository.Delete(999));
    }

    [Test]
    public void GetById_ShouldReturnNationality_WhenFound()
    {
        // Act
        NationalityDto? nationality = _repository.GetById(3);

        // Assert
        Assert.That(nationality, Is.Not.Null);
        Assert.That(nationality!.Name, Is.EqualTo("Canadian"));
    }

    [Test]
    public void GetById_ShouldReturnNull_WhenNotFound()
    {
        // Act
        NationalityDto? nationality = _repository.GetById(999);

        // Assert
        Assert.That(nationality, Is.Null);
    }

    [Test]
    public void Search_ShouldReturnResults()
    {
        // Act
        IEnumerable<NationalityDto> results = _repository.Search("an");

        // Assert
        Assert.That(results, Is.Not.Empty);
        Assert.That(results.Any(n => n.Name.Contains("Canadian")));
    }

    [Test]
    public void Search_ShouldReturnEmpty_WhenNoResults()
    {
        // Act
        IEnumerable<NationalityDto> results = _repository.Search("xyz");

        // Assert
        Assert.That(results, Is.Empty);
    }
}