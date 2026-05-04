create procedure usp_GetGenresForBook
	@BookID int
as
begin
	set nocount on;

	select g.GenreID, g.Name, g.ParentID, g.Description, g.IsForKids, g.IsActive, g.CreateDate, g.UpdateDate
    from GenreBooks gb
		inner join Genres g on gb.GenreID = g.GenreID
    where gb.BookID = @BookID and g.IsActive = 1;

	return 0;
end