using Library.DTO.Borrowing;
using Library.Repositories;
using Library.Services.Interfaces.Repositories;

namespace Library.Tests.Repositories;

internal class SubscriptionRepositoryTests : RepositoryTestBase
{
    private ISubscriptionRepository _repository = null!;

    [SetUp]
    public void TestSetup()
    {
        _repository = _unitOfWork.SubscriptionRepository;
    }

    [Test]
    public void Insert_ShouldInsert()
    {
        SubscriptionDto subscription = new()
        {
            CustomerId = 1,
            DurationType = 1,
            StartDate = DateTime.Now,
            EndDate = DateTime.Now.AddMonths(1),
            Price = 49.99m
        };

        // Act
        int newSubscriptionId = _repository.Insert(subscription);
        SubscriptionDto? insertedSubscription = _repository.GetById(newSubscriptionId);

        // Assert
        Assert.That(newSubscriptionId, Is.GreaterThan(0));
        Assert.That(newSubscriptionId, Is.EqualTo(insertedSubscription!.SubscriptionID));
        Assert.That(insertedSubscription, Is.Not.Null);
        Assert.That(insertedSubscription!.CustomerId, Is.EqualTo(subscription.CustomerId));
        Assert.That(insertedSubscription.DurationType, Is.EqualTo(subscription.DurationType));
        Assert.That(insertedSubscription.StartDate.Date, Is.EqualTo(subscription.StartDate.Date));
        Assert.That(insertedSubscription.EndDate.Date, Is.EqualTo(subscription.EndDate.Date));
        Assert.That(insertedSubscription.Price, Is.EqualTo(subscription.Price));
    }

    //[Test]
    //public void Insert_ShouldNotInsert()
    //{
    //    SubscriptionDto subscription = new()
    //    {
            
    //    };

    //    // Act & Assert
    //    Assert.Throws<SqlException>(() => _repository.Insert(subscription));
    //}

    [Test]
    public void Update_ShouldUpdate()
    {
        SubscriptionDto subscription = _repository.GetById(1)!;
        subscription.Price = 59.99m;

        // Act 
        _repository.Update(subscription);
        SubscriptionDto? updatedSubscription = _repository.GetById(1);

        // Assert
        Assert.That(updatedSubscription, Is.Not.Null);
        Assert.That(updatedSubscription!.Price, Is.EqualTo(subscription.Price));
        Assert.That(updatedSubscription.EndDate, Is.EqualTo(subscription.EndDate));
    }

    //[Test]
    //public void Update_ShouldNotUpdate()
    //{
    //    SubscriptionDto subscription = _repository.GetById(1)!;
        

    //    // Act & Assert
    //    Assert.Throws<SqlException>(() => _repository.Update(subscription));
    //}

    [Test]
    public void Delete_ShouldDelete()
    {
        // Act
        _repository.Delete(2);
        SubscriptionDto? deletedSubscription = _repository.GetById(2);

        // Assert
        Assert.That(deletedSubscription, Is.Null);
    }

    [Test]
    public void Delete_ShouldNotDelete_NonexistentId()
    {
        // Act & Assert 
        Assert.DoesNotThrow(() => _repository.Delete(9999));
    }

    [Test]
    public void GetById_ShouldReturnSubscription_WhenFound()
    {
        // Act 
        SubscriptionDto? subscription = _repository.GetById(3);

        // Assert
        Assert.That(subscription, Is.Not.Null);
        Assert.That(subscription!.SubscriptionID, Is.EqualTo(3));
    }

    [Test]
    public void GetById_ShouldReturnNull_WhenNotFound()
    {
        // Act
        SubscriptionDto? subscription = _repository.GetById(9999);

        // Assert
        Assert.That(subscription, Is.Null);
    }

    [Test]
    public void Search_ShouldReturnActiveSubscriptions()
    {
        // Act 
        IEnumerable<SubscriptionDto> results = _repository.Search("9.99");

        // Assert
        Assert.That(results, Is.Not.Empty);
        Assert.That(results.All(s => s.Price.ToString().Contains("9.99")));
    }

    [Test]
    public void Search_ShouldReturnEmpty_WhenNoResults()
    {
        // Act 
        IEnumerable<SubscriptionDto> subscriptions = _repository.Search("NonExistentSubscription");

        // Assert
        Assert.That(subscriptions, Is.Empty);
    }
}
