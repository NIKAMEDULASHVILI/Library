create procedure usp_InsertBorrowingDetail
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

	insert into BorrowingsDetails (BookID, BorrowingID, Quantity, UnitPrice)
	values (@BookID, @BorrowingID, @Quantity, @UnitPrice)
	
	return 0;
end