create procedure usp_SearchBorrowings
	@SearchTerm nvarchar(100)
as
begin
	set nocount on;

	select *
	from vw_BorrowingDetails
	where BorrowDate like '%' + @SearchTerm + '%'
	   or DueDate like '%' + @SearchTerm + '%'
	   or ReturnDate like '%' + @SearchTerm + '%'

	return 0;
end