using Library.DTO.Attributes;
using Library.DTO.People;

namespace Library.DTO.Books;

public class BookDto
{
    [IgnoreForInsert]
    public int BookID { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Annotation { get; set; }

    public int? PublisherID { get; set; }

    public string ISBN { get; set; } = string.Empty;

    public int PublishedYear { get; set; }

    public byte Condition { get; set; }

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
