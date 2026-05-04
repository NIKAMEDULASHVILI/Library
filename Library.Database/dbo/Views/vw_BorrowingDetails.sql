create view vw_BorrowingDetails
as
select b.BorrowingID, b.CustomerID, b.SubscriptionID, b.BorrowDate, 
	   b.DueDate, b.ReturnDate, b.IsCancelled, b.CreateDate, b.UpdateDate
from Borrowings b
where b.IsCancelled = 0