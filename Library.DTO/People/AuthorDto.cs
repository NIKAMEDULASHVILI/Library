using Library.DTO.Attributes;

namespace Library.DTO.People;

public class AuthorDto
{
    [IgnoreForInsert]
    public int AuthorID { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string? LastName { get; set; } 
    public char Gender { get; set; }
    public DateTime? BirthDate { get; set; }
    public int? NationalityID { get; set; }
    public int? CityID { get; set; }
    public string? Biography { get; set; }
    public string? Comment { get; set; }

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
