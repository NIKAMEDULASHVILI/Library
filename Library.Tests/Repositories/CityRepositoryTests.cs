using Library.DTO.Shared;
using Library.Repositories;
using Library.Services.Interfaces.Repositories;

namespace Library.Tests.Repositories;

[TestFixture]
internal class CityRepositoryTests : RepositoryTestBase
{
    private ICityRepository _repository = null!;

    [SetUp]
    public void TestSetup()
    {
        _repository = _unitOfWork.CityRepository;
    }

    [Test]
    public void Insert_ShouldInsert()
    {
        CityDto city = new()
        {
            Name = "Tbilisi",
            CountryID = 1
        };

        // Act
        int newCityId = _repository.Insert(city);
        CityDto? insertedCity = _repository.GetById(newCityId);

        // Assert
        Assert.That(newCityId, Is.GreaterThan(0));
        Assert.That(newCityId, Is.EqualTo(insertedCity!.CityID));
        Assert.That(insertedCity, Is.Not.Null);
        Assert.That(insertedCity!.Name, Is.EqualTo(city.Name));
        Assert.That(insertedCity.CountryID, Is.EqualTo(city.CountryID));
    }

    [Test]
    public void Insert_ShouldNotInsert()
    {
        CityDto city = new()
        {
            Name = null!,
            CountryID = 1
        };

        // Act & Assert
        Assert.Throws<SqlException>(() => _repository.Insert(city));
    }

    [Test]
    public void Update_ShouldUpdate()
    {
        CityDto city = _repository.GetById(1)!;
        city.Name = "Updated City Name";
        city.Description = "Updated Description";

        // Act
        _repository.Update(city);
        CityDto? updatedCity = _repository.GetById(1);

        // Assert
        Assert.That(updatedCity, Is.Not.Null);
        Assert.That(updatedCity!.Name, Is.EqualTo(city.Name));
        Assert.That(updatedCity!.Description, Is.EqualTo(city.Description));
    }

    [Test]
    public void Update_ShouldNotUpdate()
    {
        CityDto city = _repository.GetById(1)!;
        city.Name = null!;

        // Act & Assert
        Assert.Throws<SqlException>(() => _repository.Update(city));
    }

    [Test]
    public void Delete_ShouldDelete()
    {
        //Act
        _repository.Delete(2);
        CityDto? deletedCity = _repository.GetById(2);

        //Assert
        Assert.That(deletedCity, Is.Null);
    }

    [Test]
    public void Delete_ShouldNotDelete_NonExistentId()
    {
        // Act & Assert
        Assert.DoesNotThrow(() => _repository.Delete(9999));
    }

    [Test]
    public void GetById_ShouldReturnCity_WhenFound()
    {
        // Act
        CityDto? city = _repository.GetById(3);

        // Assert
        Assert.That(city, Is.Not.Null);
        Assert.That(city!.Name, Is.EqualTo("Toronto"));
    }

    [Test]
    public void GetById_ShouldReturnNull_WhenNotFound()
    {

        // Act
        CityDto? city = _repository.GetById(999);

        // Assert
        Assert.That(city, Is.Null);
    }

    [Test]
    public void Search_ShouldReturnResults()
    {
        // Act
        IEnumerable<CityDto> results = _repository.Search("t");

        // Assert
        Assert.That(results, Is.Not.Empty);
        Assert.That(results.Any(c => c.Name.Contains("Toronto")));
    }

    [Test]
    public void Search_ShouldReturnEmpty_WhenNoResults()
    {
        // Act
        IEnumerable<CityDto> results = _repository.Search("NonExistentCountry");

        // Assert
        Assert.That(results, Is.Empty);
    }
}
