create procedure usp_UpdateBorrowingDetail
	@BookID int,
	@BorrowingID int,
	@Quantity int,
	@UnitPrice money
as
begin
	set nocount on;

	if dbo.fn_IsUnitPriceValidForBorrowing(@BorrowingID, @UnitPrice) = 0
	begin
		RAISERROR('Invalid UnitPrice: must be 0 for subscription-based borrowings.', 16, 1);
		return -1;
	end

	update BorrowingsDetails
	set Quantity = @Quantity,
		UnitPrice = @UnitPrice
	where BookID = @BookID and BorrowingID = @BorrowingID

	return 0;
end