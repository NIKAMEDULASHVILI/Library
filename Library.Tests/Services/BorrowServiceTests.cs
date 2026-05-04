using Library.DTO.Borrowing;
using Library.Services;
using Library.Services.Interfaces.Repositories;
using Moq;

namespace Library.Tests.Services;

[TestFixture]
internal class BorrowServiceTests
{
    private Mock<IUnitOfWork> _unitOfWorkMock;
    private Mock<IBorrowingRepository> _borrowingRepositoryMock;
    private BorrowService _borrowService;

    [SetUp]
    public void TestSetup()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _borrowingRepositoryMock = new Mock<IBorrowingRepository>();

        _unitOfWorkMock
            .Setup(unitOfWork => unitOfWork.BorrowingRepository)
            .Returns(_borrowingRepositoryMock.Object);

        _borrowService = new BorrowService(_unitOfWorkMock.Object);
    }


    [Test]
    public void BorrowBook_ShouldInsertBorrowing_WhenDataIsValid()
    {
        // Arrange
        var borrowingDto = new BorrowingDto
        {
            CustomerId = 1,
            SubscriptionID = null,
            DueDate = DateTime.UtcNow.AddDays(14)
        };

        _borrowingRepositoryMock
            .Setup(borrowingRepository =>borrowingRepository.Insert(It.IsAny<BorrowingDto>()))
            .Returns(1);

        // Act
        var borrowingId = _borrowService.BorrowBook(borrowingDto);

        // Assert
        Assert.That(borrowingId, Is.EqualTo(1));

        _borrowingRepositoryMock.Verify(
            borrowingRepository =>
            borrowingRepository.Insert(
            It.Is<BorrowingDto>(borrow =>borrow.BorrowDate != default)),
            Times.Once);
    }

    [Test]
    public void BorrowBook_ShouldThrow_WhenBorrowingIsNull()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            _borrowService.BorrowBook(null!));
    }

    [Test]
    public void BorrowBook_ShouldRollback_WhenInsertFails()
    {
        // Arrange
        var borrowingDto = new BorrowingDto
        {
            CustomerId = 1,
            DueDate = DateTime.UtcNow.AddDays(7)
        };

        _borrowingRepositoryMock
            .Setup(borrowingRepository =>
             borrowingRepository.Insert(It.IsAny<BorrowingDto>()))
            .Throws(new Exception("Database error"));

        // Act & Assert
        Assert.Throws<Exception>(() =>
            _borrowService.BorrowBook(borrowingDto));

        _unitOfWorkMock.Verify(
        unitOfWork => unitOfWork.RollbackTransaction(),
        Times.Once);

        _unitOfWorkMock.Verify(
            unitOfWork => unitOfWork.CommitTransaction(),
            Times.Never);
    }


    [Test]
    public void ReturnBook_ShouldSetReturnDate_WhenBorrowingExists()
    {
        // Arrange
        var borrowingDto = new BorrowingDto
        {
            BorrowingId = 1,
            ReturnDate = null
        };

        _borrowingRepositoryMock
            .Setup(borrowingRepository => borrowingRepository.GetById(1))
            .Returns(borrowingDto);

        // Act
        _borrowService.ReturnBook(1);

        // Assert
        _borrowingRepositoryMock.Verify(
            borrowingRepository =>
            borrowingRepository.Update(
            It.Is<BorrowingDto>(borrow =>
            borrow.ReturnDate != null)),
            Times.Once);
    }

    [Test]
    public void ReturnBook_ShouldThrow_WhenBorrowingDoesNotExist()
    {
        // Arrange
        _borrowingRepositoryMock
            .Setup(borrowingRepository =>borrowingRepository.GetById(It.IsAny<int>()))
            .Returns((BorrowingDto?)null);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            _borrowService.ReturnBook(1));

        _borrowingRepositoryMock.Verify(
            borrowingRepository =>
            borrowingRepository.Update(It.IsAny<BorrowingDto>()),
            Times.Never);
    }

    [Test]
    public void ReturnBook_ShouldThrow_WhenAlreadyReturned()
    {
        // Arrange
        var borrowingDto = new BorrowingDto
        {
            BorrowingId = 1,
            ReturnDate = DateTime.UtcNow
        };

        _borrowingRepositoryMock
            .Setup(borrowingRepository => borrowingRepository.GetById(1))
            .Returns(borrowingDto);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            _borrowService.ReturnBook(1));

        _borrowingRepositoryMock.Verify(
            borrowingRepository =>
            borrowingRepository.Update(It.IsAny<BorrowingDto>()),
            Times.Never);
    }



    [Test]
    public void CancelBorrowing_ShouldCancelBorrowing_WhenNotCancelled()
    {
        // Arrange
        var borrowingDto = new BorrowingDto
        {
            BorrowingId = 1,
            IsCancelled = false
        };

        _borrowingRepositoryMock
            .Setup(borrowingRepository => borrowingRepository.GetById(1))
            .Returns(borrowingDto);

        // Act
        _borrowService.CancelBorrowing(1);

        // Assert
        _borrowingRepositoryMock.Verify(
            borrowingRepository =>
            borrowingRepository.Update(
            It.Is<BorrowingDto>(borrow =>
             borrow.IsCancelled)),
            Times.Once);
    }

    [Test]
    public void CancelBorrowing_ShouldThrow_WhenBorrowingDoesNotExist()
    {
        // Arrange
        _borrowingRepositoryMock
            .Setup(borrowingRepository =>
             borrowingRepository.GetById(It.IsAny<int>()))
            .Returns((BorrowingDto?)null);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => _borrowService.CancelBorrowing(1));
    }

    [Test]
    public void CancelBorrowing_ShouldThrow_WhenAlreadyCancelled()
    {
        // Arrange
        var borrowingDto = new BorrowingDto
        {
            BorrowingId = 1,
            IsCancelled = true
        };

        _borrowingRepositoryMock
            .Setup(borrowingRepository => borrowingRepository.GetById(1))
            .Returns(borrowingDto);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            _borrowService.CancelBorrowing(1));

        _borrowingRepositoryMock.Verify(
            borrowingRepository =>
            borrowingRepository.Update(It.IsAny<BorrowingDto>()),
            Times.Never);
    }
}
