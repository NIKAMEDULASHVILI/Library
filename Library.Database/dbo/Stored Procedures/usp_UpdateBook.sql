create procedure usp_UpdateBook
	@BookID int,
	@Title nvarchar(225),
	@Annotation nvarchar(max),
	@PublisherID int = null,
	@ISBN varchar(13),
	@PublishedYear int,
	@Condition tinyint,
	@Comment nvarchar(500) = null
as
begin
	set nocount on;

	update Books
	set	Title = @Title,
		Annotation = @Annotation,
		PublisherID = @PublisherID,
		ISBN = @ISBN,
		PublishedYear = @PublishedYear,
		Condition = @Condition,
		Comment = @Comment,
		UpdateDate = GETDATE()
	where BookID = @BookID;

	return 0;
end