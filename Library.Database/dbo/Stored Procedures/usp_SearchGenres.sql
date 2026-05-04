create procedure usp_SearchGenres
	@SearchTerm nvarchar(100)
as
begin
	set nocount on;

	select *
	from vw_GenreDetails
	where Name like '%' + @SearchTerm + '%'
	   or Description like '%' + @SearchTerm + '%'
	order by Name;
	return 0;
end