create procedure usp_GetAuthor
	@AuthorID int
as
begin
	set nocount on;

	select *
	from vw_AuthorDetails
	where AuthorID = @AuthorID;

	return 0;
end