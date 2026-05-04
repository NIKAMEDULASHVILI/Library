using Library.DTO.People;
using Library.Services.Interfaces.Repositories;
using Library.Services.Interfaces.Services;

namespace Library.Services;

public sealed class CustomerService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(IUnitOfWork unitOfWork, IEmailService emailService)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _emailService = emailService ?? throw new ArgumentNullException(nameof(emailService));
        _customerRepository = _unitOfWork.CustomerRepository;
    }

    public int RegisterCustomer(string firstName, string lastName, string email, string phone, string pin)
    {
        ValidateCustomerData(firstName, lastName, email, phone, pin);

        var customer = new CustomerDto
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Phone = phone,
            PIN = pin
        };

        int customerId;

        try
        {
            _unitOfWork.OpenConnection();
            _unitOfWork.BeginTransaction();
            customerId = _customerRepository.Insert(customer);
            _unitOfWork.CommitTransaction();
        }
        catch
        {
            _unitOfWork.RollbackTransaction();
            throw;
        }
        finally
        {
            _unitOfWork.CloseConnection();
        }

        SendWelcomeMail(firstName, lastName, email);

        return customerId;
    }


    public void EditCustomer(
    int customerId,
    string firstName,
    string lastName,
    string email,
    string phone)
    {
        ValidateCustomerData(firstName, lastName, email, phone, pin: "0000");

        try
        {
            _unitOfWork.OpenConnection();

            var customer = _customerRepository.GetById(customerId)?? throw new InvalidOperationException("Customer not found");

            customer.FirstName = firstName;
            customer.LastName = lastName;
            customer.Email = email;
            customer.Phone = phone;

            _unitOfWork.BeginTransaction();
            _customerRepository.Update(customer);
            _unitOfWork.CommitTransaction();
        }
        catch
        {
            _unitOfWork.RollbackTransaction();
            throw;
        }
        finally
        {
            _unitOfWork.CloseConnection();
        }
    }

    public void DeleteCustomer(int customerId)
    {
        try
        {
            _unitOfWork.OpenConnection();

            var customer = _customerRepository.GetById(customerId)?? throw new InvalidOperationException("Customer not found");

            _unitOfWork.BeginTransaction();
            _customerRepository.Delete(customerId);
            _unitOfWork.CommitTransaction();
        }
        catch
        {
            _unitOfWork.RollbackTransaction();
            throw;
        }
        finally
        {
            _unitOfWork.CloseConnection();
        }
    }


    private void SendWelcomeMail(string firstName, string lastName, string email)
    {
        var subject = "Welcome to Our Service!";
        var body = $"Dear {firstName} {lastName},\n\nThank you for registering with us.\n\nBest regards,\nThe Team";
        _emailService.SendEmail(email, subject, body);
    }

    public void SetCity(int customerId, int cityId)
    {
        try
        {
            _unitOfWork.OpenConnection();
            var customer = _customerRepository.GetById(customerId) ?? throw new InvalidOperationException("Customer not found");
            customer.CityID = cityId;

            _unitOfWork.BeginTransaction();
            _customerRepository.Update(customer);
            _unitOfWork.CommitTransaction();
        }
        catch
        {
            _unitOfWork.RollbackTransaction();
            throw;
        }
        finally
        {
            _unitOfWork.CloseConnection();
        }
    }

    private static void ValidateCustomerData(
        string firstName,
        string lastName,
        string email,
        string phone,
        string pin)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name is required.", nameof(firstName));

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name is required.", nameof(lastName));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required.", nameof(email));

        if (!email.Contains('@'))
            throw new ArgumentException("Email format is invalid.", nameof(email));

        if (string.IsNullOrWhiteSpace(phone))
            throw new ArgumentException("Phone is required.", nameof(phone));

        if (string.IsNullOrWhiteSpace(pin))
            throw new ArgumentException("PIN is required.", nameof(pin));

        if (pin.Length != 4 || !pin.All(char.IsDigit))
            throw new ArgumentException("PIN must be exactly 4 digits.", nameof(pin));
    }
}