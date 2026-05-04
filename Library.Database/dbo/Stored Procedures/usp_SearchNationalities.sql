create procedure usp_SearchNationalities
	@SearchTerm nvarchar(100)
as
begin
	set nocount on;

	select *
	from vw_NationalityDetails
	where Name like '%' + @SearchTerm + '%'
	order by Name;

	return 0;
end