using Library.DTO.Shared;
using Library.Repositories;
using Library.Services.Interfaces.Repositories;

namespace Library.Tests.Repositories;

[TestFixture]
internal class CountryRepositoryTests : RepositoryTestBase
{
    private ICountryRepository _repository = null!;

    [SetUp]
    public void TestSetup()
    {
        _repository = _unitOfWork.CountryRepository;
    }

    [Test]
    public void Insert_ShouldInsert()
    {
        CountryDto country = new()
        {
            Name = "Georgia",
            Description = "Country in the Caucasus region"
        };

        // Act
        _unitOfWork.OpenConnection();
        int newCountryId = _repository.Insert(country);
        CountryDto? insertedCountry = _repository.GetById(newCountryId);
        _unitOfWork.CloseConnection();

        // Assert
        Assert.That(newCountryId, Is.GreaterThan(0));
        Assert.That(newCountryId, Is.EqualTo(insertedCountry!.CountryID));
        Assert.That(insertedCountry, Is.Not.Null);
        Assert.That(insertedCountry!.Name, Is.EqualTo(country.Name));
        Assert.That(insertedCountry.Description, Is.EqualTo(country.Description));
    }

    [Test]
    public void Insert_ShouldNotInsert()
    {
        CountryDto country = new()
        {
            Name = null!,
            Description = "Country in the Caucasus region"
        };

        // Act & Assert
        _unitOfWork.OpenConnection();
        Assert.Throws<SqlException>(() => _repository.Insert(country));
        _unitOfWork.CloseConnection();
    }

    [Test]
    public void Update_ShouldUpdate()
    {
        _unitOfWork.OpenConnection();
        CountryDto country = _repository.GetById(1)!;
        country.Name = $"{country.Name} Updated";
        country.Description = "Updated Description";

        // Act
        _repository.Update(country);
        CountryDto? updatedCountry = _repository.GetById(1);
        _unitOfWork.CloseConnection();

        // Assert
        Assert.That(updatedCountry, Is.Not.Null);
        Assert.That(updatedCountry!.Name, Is.EqualTo(country.Name));
        Assert.That(updatedCountry.Description, Is.EqualTo(country.Description));
    }

    [Test]
    public void Update_ShouldNotUpdate()
    {
        _unitOfWork.OpenConnection();
        CountryDto country = _repository.GetById(1)!;
        country.Name = null!;

        // Act & Assert
        Assert.Throws<SqlException>(() => _repository.Update(country));
        _unitOfWork.CloseConnection();
    }

    [Test]
    public void Delete_ShouldDelete()
    {
        // Act
        _unitOfWork.OpenConnection();
        _repository.Delete(2);
        CountryDto? deletedCountry = _repository.GetById(2);
        _unitOfWork.CloseConnection();

        // Assert
        Assert.That(deletedCountry, Is.Null);
    }

    [Test]
    public void GetById_ShouldReturnCountry_WhenFound()
    {
        // Act
        _unitOfWork.OpenConnection();
        CountryDto? country = _repository.GetById(3);
        _unitOfWork.CloseConnection();

        //todo: This condition will not work after update.
        // Assert
        Assert.That(country, Is.Not.Null);
        Assert.That(country!.Name, Is.EqualTo("Armenia"));
    }

    [Test]
    public void GetById_ShouldReturnNull_WhenNotFound()
    {
        // Act
        _unitOfWork.OpenConnection();
        CountryDto? country = _repository.GetById(999);
        _unitOfWork.CloseConnection();

        // Assert
        Assert.That(country, Is.Null);
    }

    [Test]
    public void Search_ShouldReturnResults()
    {
        // Act
        _unitOfWork.OpenConnection();
        IEnumerable<CountryDto> results = _repository.Search("a").ToList();
        _unitOfWork.CloseConnection();

        // Assert
        Assert.That(results, Is.Not.Empty);
        Assert.That(results.Any(c => c.Name.Contains("Azerbaijan")));
    }

    [Test]
    public void Search_ShouldReturnEmpty_WhenNoResults()
    {
        // Act
        _unitOfWork.OpenConnection();
        IEnumerable<CountryDto> results = _repository.Search("NonExistentCountry");
        _unitOfWork.CloseConnection();

        // Assert
        Assert.That(results, Is.Empty);
    }

    [Test]
    public void Transaction_ShouldCommit()
    {
        // Arrange
        List<CountryDto> countriesToInsert = new()
        {
            new CountryDto { Name = "TestCountry1", Description = "Description1" },
            new CountryDto { Name = "TestCountry2", Description = "Description2" },
            new CountryDto { Name = "TestCountry3", Description = "Description3" }
        };
        SortedSet<int> insertedIds = new();
        SortedSet<int> loadedIds = new();

        // Act
        _unitOfWork.OpenConnection();
        _unitOfWork.BeginTransaction();
        foreach (var country in countriesToInsert)
        {
            int id = _repository.Insert(country);
            insertedIds.Add(id);
        }
        _unitOfWork.CommitTransaction();

        foreach (var id in insertedIds)
        {
            CountryDto? loadedCountry = _repository.GetById(id);
            if (loadedCountry != null)
                loadedIds.Add(loadedCountry.CountryID);
        }
        _unitOfWork.CloseConnection();

        // Assert
        Assert.That(insertedIds.Count, Is.EqualTo(countriesToInsert.Count));
        Assert.That(loadedIds.Count, Is.EqualTo(countriesToInsert.Count));
        Assert.That(loadedIds.SetEquals(insertedIds), Is.True);
    }

    [Test]
    public void Transaction_ShouldRollback()
    {
        // Arrange
        List<CountryDto> countriesToInsert = new()
        {
            new CountryDto { Name = "TestCountry4", Description = "Description1" },
            new CountryDto { Name = "TestCountry5", Description = "Description2" },
            new CountryDto { Name = "TestCountry6", Description = "Description3" }
        };
        SortedSet<int> insertedIds = new();
        SortedSet<int> loadedIds = new();

        // Act
        _unitOfWork.OpenConnection();
        _unitOfWork.BeginTransaction();
        foreach (var country in countriesToInsert)
        {
            int id = _repository.Insert(country);
            insertedIds.Add(id);
        }
        _unitOfWork.RollbackTransaction();

        foreach (var id in insertedIds)
        {
            CountryDto? loadedCountry = _repository.GetById(id);
            if (loadedCountry != null)
                loadedIds.Add(loadedCountry.CountryID);
        }
        _unitOfWork.CloseConnection();

        // Assert
        Assert.That(insertedIds.Count, Is.EqualTo(countriesToInsert.Count));
        Assert.That(loadedIds.Count, Is.EqualTo(0));
        Assert.That(loadedIds.SetEquals(insertedIds), Is.False);
    }
}