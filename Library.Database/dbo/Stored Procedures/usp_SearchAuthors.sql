create procedure usp_SearchAuthors
	@SearchTerm nvarchar(100)
as
begin
	set nocount on;

	select *
	from vw_AuthorDetails
	where FirstName like '%' + @SearchTerm + '%'  
	   or LastName like '%' + @SearchTerm + '%'
	   or Gender like '%' + @SearchTerm + '%'
	   or Biography like '%' + @SearchTerm + '%'
	   or Comment like '%' + @SearchTerm + '%'
	   or BirthDate like '%' + @SearchTerm + '%'
	order by FirstName, LastName;

	return 0;
end