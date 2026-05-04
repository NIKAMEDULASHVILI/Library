create procedure usp_DeleteCustomer
	@CustomerID int
as
begin
	set nocount on;

	update Customers
	set IsActive = 0,
		UpdateDate = GETDATE()
	where CustomerID = @CustomerID and IsActive = 1;

	return 0;
end