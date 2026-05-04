create procedure usp_SearchPublishers
	@SearchTerm nvarchar(100)
as
begin
	set nocount on;

	select *
	from vw_PublisherDetails
	where Name like '%' + @SearchTerm + '%'
	   or Email like '%' + @SearchTerm + '%'
	   or Phone like '%' + @SearchTerm + '%'
	   or Website like '%' + @SearchTerm + '%'
	   or AddressLine1 like '%' + @SearchTerm + '%'
	   or AddressLine2 like '%' + @SearchTerm + '%'
	   or ZipCode like '%' + @SearchTerm + '%'
	order by Name;

	return 0;
end