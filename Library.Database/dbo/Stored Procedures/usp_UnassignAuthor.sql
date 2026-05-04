create procedure usp_UnassignAuthor
	@BookID int,
	@AuthorID int
as
begin
	set nocount on;

	if not exists (select 1 from Books where BookID = @BookID)
	begin
		raiserror('BookID %d does not exist.', 16, 1, @BookID);
		return;
	end

	if not exists (select 1 from Authors where AuthorID = @AuthorID)
	begin
		raiserror('AuthorID %d does not exist.', 16, 1, @AuthorID);
		return;
	end

	if not exists (select 1 from AuthorBooks where BookID = @BookID and AuthorID = @AuthorID)
	begin
		raiserror('AuthorID %d is not assigned to BookID %d.', 16, 1, @AuthorID, @BookID);
		return;
	end

	delete from AuthorBooks
	where BookID = @BookID and AuthorID = @AuthorID;
end