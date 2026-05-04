create procedure usp_GetBorrowing
	@BorrowingID int
as
begin
	set nocount on;

	select *
	from vw_BorrowingDetails
	where BorrowingID = @BorrowingID;

	return 0;
end