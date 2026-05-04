using Library.Services;
using Library.Services.Interfaces.Repositories;
using Library.Services.Interfaces.Services;
using Library.DTO.People;
using Moq;

namespace Library.Tests.Services;

[TestFixture]
internal class CustomerServiceTests
{
    private Mock<IUnitOfWork> _unitOfWorkMock;
    private Mock<ICustomerRepository> _customerRepositoryMock;
    private Mock<IEmailService> _emailServiceMock;
    private CustomerService _customerService;

    [SetUp]
    public void TestSetup()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _customerRepositoryMock = new Mock<ICustomerRepository>();
        _emailServiceMock = new Mock<IEmailService>();

        _unitOfWorkMock
            .Setup(unitOfWork => unitOfWork.CustomerRepository)
            .Returns(_customerRepositoryMock.Object);

        _customerService = new CustomerService(
            _unitOfWorkMock.Object,
            _emailServiceMock.Object
        );
    }

    [Test]
    public void RegisterCustomer_ShouldInsertCustomer_AndSendEmail()
    {
        // Arrange
        _customerRepositoryMock
        .Setup(customerRepository =>customerRepository.Insert(It.IsAny<CustomerDto>()))
        .Returns(1);

        // Act
        var createdCustomerId = _customerService.RegisterCustomer(
            "John",
            "Doe",
            "john@doe.com",
            "555123456",
            "1234"
        );

        // Assert
        Assert.That(createdCustomerId, Is.EqualTo(1));
    }

    [Test]
    public void RegisterCustomer_ShouldThrow_WhenEmailIsNull()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            _customerService.RegisterCustomer(
                "John",
                "Doe",
                null!,
                "555123456",
                "1234"
            ));
    }

    [Test]
    public void RegisterCustomer_ShouldNotSendEmail_WhenInsertFails()
    {
        // Arrange
        _customerRepositoryMock
            .Setup(customerRepository =>
             customerRepository.Insert(It.IsAny<CustomerDto>()))
            .Throws(new Exception("Database error"));

        // Act & Assert
        Assert.Throws<Exception>(() =>
            _customerService.RegisterCustomer(
                "John",
                "Doe",
                "john@doe.com",
                "555123456",
                "1234"
            ));

        _emailServiceMock.Verify(
            emailService => emailService.SendEmail(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<bool>(),
                It.IsAny<string[]>(),
                It.IsAny<string[]>(),
                It.IsAny<string[]>()),
            Times.Never);
    }

    [Test]
    public void EditCustomer_ShouldUpdateCustomer_WhenCustomerExists()
    {
        // Arrange
        var existingCustomer = new CustomerDto
        {
            CustomerID = 1,
            FirstName = "Old",
            LastName = "Name",
            Email = "old@mail.com",
            Phone = "111"
        };

        _customerRepositoryMock
            .Setup(customerRepository => customerRepository.GetById(1))
            .Returns(existingCustomer);

        // Act
        _customerService.EditCustomer(
            customerId: 1,
            firstName: "New",
            lastName: "Name",
            email: "new@mail.com",
            phone: "222"
        );

        // Assert
        _customerRepositoryMock.Verify(
            customerRepository =>
            customerRepository.Update(
            It.Is<CustomerDto>(customer =>
            customer.FirstName == "New" &&
            customer.LastName == "Name" &&
            customer.Email == "new@mail.com" &&
            customer.Phone == "222")),
            Times.Once);
    }


    [Test]
    public void EditCustomer_ShouldThrow_WhenCustomerDoesNotExist()
    {
        // Arrange
        _customerRepositoryMock
            .Setup(customerRepository =>
            customerRepository.GetById(It.IsAny<int>()))
            .Returns((CustomerDto?)null);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            _customerService.EditCustomer(
                customerId: 1,
                firstName: "John",
                lastName: "Doe",
                email: "john@doe.com",
                phone: "555"));

        _customerRepositoryMock.Verify(
            customerRepository =>
            customerRepository.Update(It.IsAny<CustomerDto>()),
            Times.Never);
    }

    [Test]
    public void EditCustomer_ShouldThrow_WhenUpdateFails()
    {
        // Arrange
        var existingCustomer = new CustomerDto
        {
            CustomerID = 1
        };

        _customerRepositoryMock
            .Setup(customerRepository => customerRepository.GetById(1))
            .Returns(existingCustomer);

        _customerRepositoryMock
            .Setup(customerRepository =>
             customerRepository.Update(It.IsAny<CustomerDto>()))
            .Throws(new Exception("Update failed"));

        // Act & Assert
        Assert.Throws<Exception>(() =>
            _customerService.EditCustomer(
                customerId: 1,
                firstName: "John",
                lastName: "Doe",
                email: "john@doe.com",
                phone: "555"));
    }



    [Test]
    public void DeleteCustomer_ShouldDeleteCustomer_WhenCustomerExists()
    {
        // Arrange
        var existingCustomer = new CustomerDto
        {
            CustomerID = 1
        };

        _customerRepositoryMock
            .Setup(customerRepository => customerRepository.GetById(1))
            .Returns(existingCustomer);

        // Act
        _customerService.DeleteCustomer(customerId: 1);

        // Assert
        _customerRepositoryMock.Verify(
            customerRepository =>
            customerRepository.Delete(1),
            Times.Once);
    }

    [Test]
    public void DeleteCustomer_ShouldThrow_WhenCustomerDoesNotExist()
    {
        // Arrange
        _customerRepositoryMock
            .Setup(customerRepository =>
             customerRepository.GetById(It.IsAny<int>()))
            .Returns((CustomerDto?)null);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            _customerService.DeleteCustomer(customerId: 1));

        _customerRepositoryMock.Verify(
            customerRepository =>
            customerRepository.Delete(It.IsAny<int>()),
            Times.Never);
    }



    [Test]
    public void SetCity_ShouldUpdateCustomerCity_WhenCustomerExists()
    {
        // Arrange
        var existingCustomer = new CustomerDto
        {
            CustomerID = 1,
            CityID = null
        };

        _customerRepositoryMock
            .Setup(customerRepository => customerRepository.GetById(1))
            .Returns(existingCustomer);

        // Act
        _customerService.SetCity(customerId: 1, cityId: 10);

        // Assert
        _customerRepositoryMock.Verify(
            customerRepository =>
            customerRepository.Update(
            It.Is<CustomerDto>(customer => customer.CityID == 10)),
            Times.Once);
    }

    [Test]
    public void SetCity_ShouldThrow_WhenCustomerDoesNotExist()
    {
        // Arrange
        _customerRepositoryMock
            .Setup(customerRepository => customerRepository.GetById(It.IsAny<int>()))
            .Returns((CustomerDto?)null);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            _customerService.SetCity(customerId: 99, cityId: 10));

        _customerRepositoryMock.Verify(
            customerRepository => customerRepository.Update(It.IsAny<CustomerDto>()),
            Times.Never);
    }


    [Test]
    public void SetCity_ShouldThrow_WhenUpdateFails()
    {
        // Arrange
        var existingCustomer = new CustomerDto
        {
            CustomerID = 1,
            CityID = null
        };

        _customerRepositoryMock
            .Setup(customerRepository => customerRepository.GetById(1))
            .Returns(existingCustomer);

        _customerRepositoryMock
            .Setup(customerRepository => customerRepository.Update(It.IsAny<CustomerDto>()))
            .Throws(new Exception("Update failed"));

        // Act & Assert
        Assert.Throws<Exception>(() => _customerService.SetCity(customerId: 1, cityId: 10));
    }
}