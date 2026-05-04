create procedure usp_UpdateGenre
	@GenreID int,
	@Name nvarchar(50),
	@ParentID int = null,
	@Description nvarchar(500),
	@IsForKids bit
as
begin
	set nocount on;

	update Genres
	set Name = @Name,
		ParentID = @ParentID,
		Description = @Description,
		IsForKids = @IsForKids,
		UpdateDate = GETDATE()
	where GenreID = @GenreID

	return 0;
end