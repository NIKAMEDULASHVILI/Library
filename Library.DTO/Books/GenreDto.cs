using Library.DTO.Attributes;

namespace Library.DTO.Books;

public class GenreDto
{
    [IgnoreForInsert]
    public int GenreID { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? ParentID { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsForKids { get; set; }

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
