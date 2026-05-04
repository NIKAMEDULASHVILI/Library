create procedure usp_GetCustomer
	@CustomerID int
as
begin
	set nocount on;

	select *
	from vw_CustomerDetails
	where CustomerID = @CustomerID;

	return 0;
end