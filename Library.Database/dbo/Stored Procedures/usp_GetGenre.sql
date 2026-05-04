create procedure usp_GetGenre
	@GenreID int
as
begin
	set nocount on;

	select *
	from vw_GenreDetails
	where GenreID = @GenreID;

	return 0;
end