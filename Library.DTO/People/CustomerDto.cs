using Library.DTO.Attributes;

namespace Library.DTO.People;

public class CustomerDto
{
    [IgnoreForInsert]
    public int CustomerID { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string PIN { get; set; } = string.Empty;
    public string AddressLine1 { get; set; } = string.Empty;
    public string? AddressLine2 { get; set; }
    public string? ZipCode { get; set; }
    public int? CityID { get; set; }
    public DateTime? RegistrationDate { get; set; }

    [IgnoreForInsert]
    [IgnoreForUpdate]
    public bool IsActive { get; set; }

    [IgnoreForInsert]
    [IgnoreForUpdate]
    public DateTime CreateDate { get; set; }

    [IgnoreForInsert]
    [IgnoreForUpdate]
    public DateTime? UpdateDate { get; set; }
}
