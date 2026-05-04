create procedure usp_DeleteAuthor
	@AuthorID int
as
begin
	set nocount on;

	update Authors
	set IsActive = 0,
		UpdateDate = GETDATE()
	where AuthorID = @AuthorID and IsActive = 1;

	return 0;
end