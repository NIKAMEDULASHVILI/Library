create procedure usp_DeleteGenre
	@GenreID int
as
begin
	set nocount on;

	update Genres
	set IsActive = 0,
		UpdateDate = GETDATE()
	where GenreID = @GenreID and IsActive = 1;

	return 0;
end