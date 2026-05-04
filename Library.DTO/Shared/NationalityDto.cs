using Library.DTO.Attributes;

namespace Library.DTO.Shared;

public class NationalityDto
{
    [IgnoreForInsert]
    public int NationalityID { get; set; }
    public string Name { get; set; } = string.Empty;

    [IgnoreForInsert]
    [IgnoreForUpdate]
    public bool IsActive { get; set; }

    [IgnoreForInsert]
    [IgnoreForUpdate]
    public DateTime CreatedDate { get; set; }

    [IgnoreForInsert]
    [IgnoreForUpdate]
    public DateTime? UpdatedDate { get; set; }
}
