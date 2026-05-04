create procedure usp_InsertBook
	@Title nvarchar(225),
	@Annotation nvarchar(max),
	@PublisherID int = null,
	@ISBN varchar(13),
	@PublishedYear int,
	@Condition tinyint,
	@Comment nvarchar(500) = null,
	@BookID int output
as
begin 
	set nocount on;

	insert into Books(Title, Annotation, PublisherID, ISBN, PublishedYear, Condition, Comment)
	values (@Title, @Annotation, @PublisherID, @ISBN, @PublishedYear, @Condition, @Comment);

	set @BookID = SCOPE_IDENTITY();

	return 0;
end