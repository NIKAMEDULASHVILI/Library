create procedure usp_SearchBooks
	@SearchTerm nvarchar(100)
as
begin
	set nocount on;

	select *
	from vw_BookDetails
	where Title like '%' + @SearchTerm + '%'
       or ISBN like '%' + @SearchTerm + '%'
       or Annotation like '%' + @SearchTerm + '%'
	order by Title;
end