create procedure usp_GetBorrowingDetail
	@BookID int,
	@BorrowingID int
as
begin
	set nocount on;

	select *
	from vw_BorrowingDetailDetails
	where BookID = @BookID and BorrowingID = @BorrowingID;

	return 0;
end