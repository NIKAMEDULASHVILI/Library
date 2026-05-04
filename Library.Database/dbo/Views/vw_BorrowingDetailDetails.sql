create view vw_BorrowingDetailDetails
as
select bd.BookID, bd.BorrowingID, 
	   bd.Quantity, bd.UnitPrice
from BorrowingsDetails bd