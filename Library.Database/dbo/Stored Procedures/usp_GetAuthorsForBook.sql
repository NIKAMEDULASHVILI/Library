create procedure usp_GetAuthorsForBook
	@BookID int
as
begin
	set nocount on;

	select a.AuthorID, a.FirstName, a.LastName, a.Gender, a.BirthDate, a.NationalityID, 
		   a.CityID, a.Biography, a.Comment, a.IsActive, a.CreateDate, a.UpdateDate
    from AuthorBooks ab
		inner join Authors a on ab.AuthorID = a.AuthorID
    where ab.BookID = @BookID and a.IsActive = 1;

	return 0;
end