using Library.DTO.Attributes;

namespace Library.DTO.Shared;

public class CityDto
{
    [IgnoreForInsert]
    public int CityID { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CountryID { get; set; }
    public string? Description { get; set; }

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