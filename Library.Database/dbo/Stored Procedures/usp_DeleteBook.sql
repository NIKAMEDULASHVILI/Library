create procedure usp_DeleteBook
	@BookID int
as
begin
	set nocount on;

	update Books
	set IsActive = 0,
		UpdateDate = GETDATE()
	where BookID = @BookID and IsActive = 1;

	return 0;
end