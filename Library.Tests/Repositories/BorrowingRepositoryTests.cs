using Library.DTO.Borrowing;
using Library.Repositories;
using Library.Services.Interfaces.Repositories;

namespace Library.Tests.Repositories;

[TestFixture]
internal class BorrowingRepositoryTests : RepositoryTestBase
{
    private IBorrowingRepository _repository = null!;

    [SetUp]
    public void TestSetup()
    {
        _repository = _unitOfWork.BorrowingRepository;
    }

    [Test]
	public void Insert_ShouldInsert()
	{
		BorrowingDto borrowing = new()
		{
			CustomerId = 1,
			SubscriptionID = 1,
			BorrowDate = DateTime.Now,
			DueDate = DateTime.Now.AddDays(14),
			ReturnDate = null
		};

		//Act
		int newBorrowingId = _repository.Insert(borrowing);
		var insertedBorrowing = _repository.GetById(newBorrowingId);

		//Assert
		Assert.That(newBorrowingId, Is.GreaterThan(0));
		Assert.That(newBorrowingId, Is.EqualTo(insertedBorrowing!.BorrowingId));
		Assert.That(insertedBorrowing.CustomerId, Is.EqualTo(borrowing.CustomerId));
		Assert.That(insertedBorrowing.SubscriptionID, Is.EqualTo(borrowing.SubscriptionID));
		Assert.That(insertedBorrowing.BorrowDate.Date, Is.EqualTo(borrowing.BorrowDate.Date));
		Assert.That(insertedBorrowing.DueDate.Date, Is.EqualTo(borrowing.DueDate.Date));
		Assert.That(insertedBorrowing.ReturnDate, Is.Null);
	}

	//[Test]
	//public void Insert_ShouldNotInsert()
	//{
	//	DTO.Borrowing.BorrowingDto borrowing = new()
	//	{
			
	//	};

	//	// Act & Assert
	//	Assert.Throws<SqlException>(() => _repository.Insert(borrowing));
	//}

	[Test]
	public void Update_ShouldUpdate()
	{
		BorrowingDto borrowing = _repository.GetById(1)!;
		borrowing.ReturnDate = DateTime.Now.AddDays(12);


		// Act
		_repository.Update(borrowing);
		BorrowingDto? updatedBorrowing = _repository.GetById(1);

		// Assert

		//added assert for comment
		Assert.That(updatedBorrowing, Is.Not.Null);
		Assert.That(updatedBorrowing!.ReturnDate!.Value.Date, Is.EqualTo(borrowing.ReturnDate!.Value.Date));

    }

	//[Test]
	//public void Update_ShouldNotUpdate()
	//{
	//	BorrowingDto Borrowing = _repository.GetById(1)!;

	//	// Act & Assert
	//	Assert.Throws<SqlException>(() => _repository.Update(borrowing));
	//}

	[Test]
	public void Delete_ShouldDelete()
	{
		// Act
		_repository.Delete(2);
		BorrowingDto? deletedBorrowing = _repository.GetById(2);

		// Assert
		Assert.That(deletedBorrowing, Is.Null);
	}

	[Test]
	public void Delete_ShouldNotDelete_NonExistentId()
	{
		// Act & Assert
		Assert.DoesNotThrow(() => _repository.Delete(7890));
	}

	[Test]
	public void GetById_ShouldReturnBorrowing_WhenFound()
	{
		// Act
		BorrowingDto? borrowing = _repository.GetById(3);

		// Assert
		Assert.That(borrowing, Is.Not.Null);
		Assert.That(borrowing!.CustomerId, Is.EqualTo(3));
	}

	[Test]
	public void GetById_ShouldReturnNull_WhenNotFound()
	{
		// Act
		BorrowingDto? borrowing = _repository.GetById(9999);

		// Assert
		Assert.That(borrowing, Is.Null);
	}

    //[Test]
    //public void Search_ShouldReturnActiveBorrowings()
    //{
    //    // Act 
    //    IEnumerable<BorrowingDto> results = _repository.Search();

    //    // Assert
    //    Assert.That(results, Is.Not.Empty);
    //    Assert.That(results.All();
    //}

    //[Test]
    //public void Search_ShouldReturnEmpty_WhenNoResults()
    //{
    //    // Act 
    //    IEnumerable<SubscriptionDto> subscriptions = _repository.Search("NonExistentSubscription");

    //    // Assert
    //    Assert.That(subscriptions, Is.Empty);
    //}
}
