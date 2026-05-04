using Library.DTO.Attributes;

namespace Library.DTO.Borrowing;

public class BorrowingDto
{
    [IgnoreForInsert]
    public int BorrowingId { get; set; }
    public int CustomerId { get; set; }
    public int? SubscriptionID { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime DueDate { get; set; }   
    public DateTime? ReturnDate { get; set; }

    [IgnoreForInsert]
    [IgnoreForUpdate]
    public bool IsCancelled { get; set; }

    [IgnoreForInsert]
    [IgnoreForUpdate]
    public DateTime CreateDate { get; set; }

    [IgnoreForInsert]
    [IgnoreForUpdate]
    public DateTime? UpdateDate { get; set; }
}
