create procedure usp_InsertGenre
	@Name nvarchar(50),
	@ParentID int = null,
	@Description nvarchar(500),
	@IsForKids bit,
	@GenreID int output
as
begin
	set nocount on;

	insert into Genres (Name, ParentID, Description, IsForKids)
	values (@Name, @ParentID, @Description, @IsForKids)

	set @GenreID = SCOPE_IDENTITY();

	return 0;
end