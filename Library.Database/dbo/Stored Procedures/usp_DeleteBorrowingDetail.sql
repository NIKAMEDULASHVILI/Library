create procedure usp_DeleteBorrowingDetail
	@BookID int,
	@BorrowingID int
as
begin
	set nocount on;
	delete from BorrowingsDetails
	where BookID = @BookID and BorrowingID = @BorrowingID
	return 0;
end