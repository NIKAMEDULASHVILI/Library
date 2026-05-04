using Library.DTO.Attributes;

namespace Library.DTO.Borrowing;

public class BorrowingDetailDto
{
    [IgnoreForInsert]
    public int BookID { get; set; }
    public int BorrowingID { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
