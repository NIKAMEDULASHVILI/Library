create procedure usp_DeleteBorrowing
	@BorrowingID int
as
begin
	set nocount on;

	update Borrowings
	set IsCancelled = 1,
		UpdateDate = GETDATE()
	where BorrowingID = @BorrowingID and IsCancelled = 0;

	return 0;
end