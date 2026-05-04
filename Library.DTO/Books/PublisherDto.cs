using Library.DTO.Attributes;

namespace Library.DTO.Books;

public class PublisherDto
{
    [IgnoreForInsert]
    public int PublisherID { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string AddressLine1 { get; set; } = string.Empty;
    public string? AddressLine2 { get; set; }
    public string? ZipCode { get; set; } 
    public int CityId { get; set; }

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
