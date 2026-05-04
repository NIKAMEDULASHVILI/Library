using Library.DTO.Attributes;

namespace Library.DTO.Borrowing;

public class SubscriptionDto
{
    [IgnoreForInsert]
    public int SubscriptionID { get; set; }
    public int CustomerId { get; set; }
    public byte DurationType { get; set; }
    public DateTime StartDate { get; set; }

    [IgnoreForInsert]
    [IgnoreForUpdate]
    public DateTime EndDate { get; set; }
    public decimal Price { get; set; }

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
