create procedure usp_SearchCustomers
	@SearchTerm nvarchar(100)
as
begin
	set nocount on;

	select *
	from vw_CustomerDetails
	where FirstName like '%' + @SearchTerm + '%'
	   or LastName like '%' + @SearchTerm + '%'
	   or Email like '%' + @SearchTerm + '%'
	   or Phone like '%' + @SearchTerm + '%'
	   or PIN like '%' + @SearchTerm + '%'
	   or AddressLine1 like '%' + @SearchTerm + '%'
	   or AddressLine2 like '%' + @SearchTerm + '%'
	   or ZipCode like '%' + @SearchTerm + '%'
	   or RegistrationDate like '%' + @SearchTerm + '%'
	order by FirstName, LastName;

	return 0;
end