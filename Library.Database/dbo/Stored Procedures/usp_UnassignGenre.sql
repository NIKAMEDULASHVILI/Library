create procedure usp_UnassignGenre
	@BookID int,
	@GenreID int
as
begin
	set nocount on;

	if not exists (select 1 from Books where BookID = @BookID)
	begin
		raiserror('BookID %d does not exist.', 16, 1, @BookID);
		return;
	end

	if not exists (select 1 from Genres where GenreID = @GenreID)
	begin
		raiserror('GenreID %d does not exist.', 16, 1, @GenreID);
		return;
	end

	if not exists (select 1 from GenreBooks where BookID = @BookID and GenreID = @GenreID)
	begin
		raiserror('GenreID %d is not assigned to BookID %d.', 16, 1, @GenreID, @BookID);
		return;
	end

	delete from GenreBooks
	where BookID = @BookID and GenreID = @GenreID;
end